using System.Collections.Generic;
using UnityEngine;

namespace MotionCharacterController
{
    /// <summary>
    /// 运动学角色系统
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class MccSystem : MonoBehaviour
    {
        private static MccSystem instance;
        /// <summary>系统级自动模拟开关 由角色 Config.autoSimulation 同步</summary>
        public static bool AutoSimulation = true;

        private static float interpolationStartTime;
        private static float interpolationDeltaTime;
        private static bool autoSimulationConflictWarned;

        public static readonly List<MotionCC> Characters = new List<MotionCC>(32);
        public static readonly List<MccPhysicsMover> Movers = new List<MccPhysicsMover>(16);

        private static readonly List<MotionCC> simulationCharacters = new List<MotionCC>(32);
        private static readonly List<MccPhysicsMover> simulationMovers = new List<MccPhysicsMover>(16);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            instance = null;
            AutoSimulation = true;
            interpolationStartTime = 0f;
            interpolationDeltaTime = 0f;
            autoSimulationConflictWarned = false;
            Characters.Clear();
            Movers.Clear();
            simulationCharacters.Clear();
            simulationMovers.Clear();
        }

        private void Awake()
        {
            instance = this;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void FixedUpdate()
        {
            if (!AutoSimulation)
            {
                return;
            }

            Simulate(Time.fixedDeltaTime);
        }

        private void LateUpdate()
        {
            if (!AnyCharacterInterpolates(Characters))
            {
                return;
            }

            float factor = interpolationDeltaTime > 0f
                ? Mathf.Clamp01((Time.time - interpolationStartTime) / interpolationDeltaTime)
                : 1f;

            for (int i = 0; i < Characters.Count; i++)
            {
                MotionCC character = Characters[i];
                if (character != null && character.isActiveAndEnabled && character.Config.interpolate)
                {
                    character.InterpolationUpdate(factor);
                }
            }

            for (int i = 0; i < Movers.Count; i++)
            {
                MccPhysicsMover mover = Movers[i];
                if (mover != null && mover.isActiveAndEnabled)
                {
                    mover.InterpolationUpdate(factor);
                }
            }
        }

        /// <summary>
        /// 手动或自动驱动一整帧模拟
        /// </summary>
        /// <param name="deltaTime">时间差</param>
        public static void Simulate(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            CreatMccSystem();
            CaptureSimulationSnapshots();

            try
            {
                bool anyCharacterInterpolates = AnyCharacterInterpolates(simulationCharacters);

                for (int i = 0; i < simulationCharacters.Count; i++)
                {
                    MotionCC character = simulationCharacters[i];
                    if (character != null && character.isActiveAndEnabled)
                    {
                        character.PreSimulationTick(character.Config.interpolate);
                    }
                }

                for (int i = 0; i < simulationMovers.Count; i++)
                {
                    MccPhysicsMover mover = simulationMovers[i];
                    if (mover != null && mover.isActiveAndEnabled)
                    {
                        mover.PreSimulationTick(anyCharacterInterpolates);
                        mover.VelocityUpdate(deltaTime);
                    }
                }

                for (int i = 0; i < simulationCharacters.Count; i++)
                {
                    MotionCC character = simulationCharacters[i];
                    if (character != null && character.isActiveAndEnabled)
                    {
                        character.UpdatePhase1(deltaTime);
                    }
                }

                for (int i = 0; i < simulationMovers.Count; i++)
                {
                    MccPhysicsMover mover = simulationMovers[i];
                    if (mover != null && mover.isActiveAndEnabled)
                    {
                        mover.ApplySimulationPose();
                    }
                }

                for (int i = 0; i < simulationCharacters.Count; i++)
                {
                    MotionCC character = simulationCharacters[i];
                    if (character != null && character.isActiveAndEnabled)
                    {
                        character.UpdatePhase2(deltaTime);
                    }
                }

                interpolationStartTime = Time.time;
                interpolationDeltaTime = deltaTime;

                for (int i = 0; i < simulationMovers.Count; i++)
                {
                    MccPhysicsMover mover = simulationMovers[i];
                    if (mover != null && mover.isActiveAndEnabled)
                    {
                        mover.CommitMovement();
                    }
                }

                for (int i = 0; i < simulationCharacters.Count; i++)
                {
                    MotionCC character = simulationCharacters[i];
                    if (character != null && character.isActiveAndEnabled)
                    {
                        character.CommitSimulation(character.Config.interpolate);
                    }
                }
            }
            finally
            {
                simulationCharacters.Clear();
                simulationMovers.Clear();
            }
        }

        /// <summary>
        /// 创建系统单例
        /// </summary>
        public static void CreatMccSystem()
        {
            if (instance != null)
            {
                return;
            }

            GameObject go = new GameObject("MccSystem");
            instance = go.AddComponent<MccSystem>();
            go.hideFlags = HideFlags.NotEditable;
            DontDestroyOnLoad(go);
        }

        /// <summary>
        /// 注册角色并同步系统自动模拟开关
        /// </summary>
        /// <param name="character">角色</param>
        public static void RegisterCharacter(MotionCC character)
        {
            CreatMccSystem();
            if (!Characters.Contains(character))
            {
                Characters.Add(character);
            }

            SyncAutoSimulationFromCharacters();
        }

        /// <summary>
        /// 注销角色
        /// </summary>
        /// <param name="character">角色</param>
        public static void UnregisterCharacter(MotionCC character)
        {
            Characters.Remove(character);
            SyncAutoSimulationFromCharacters();
        }

        /// <summary>
        /// 注册物理移动器
        /// </summary>
        /// <param name="mover">移动器</param>
        public static void RegisterMover(MccPhysicsMover mover)
        {
            CreatMccSystem();
            if (!Movers.Contains(mover))
            {
                Movers.Add(mover);
            }
        }

        /// <summary>
        /// 注销物理移动器
        /// </summary>
        /// <param name="mover">移动器</param>
        public static void UnregisterMover(MccPhysicsMover mover)
        {
            Movers.Remove(mover);
        }

        /// <summary>
        /// 根据已注册角色同步 AutoSimulation 任一关闭则系统关闭
        /// </summary>
        public static void SyncAutoSimulationFromCharacters()
        {
            if (Characters.Count == 0)
            {
                return;
            }

            bool hasAutoTrue = false;
            bool hasAutoFalse = false;
            for (int i = 0; i < Characters.Count; i++)
            {
                MotionCC character = Characters[i];
                if (character == null)
                {
                    continue;
                }

                if (character.Config.autoSimulation)
                {
                    hasAutoTrue = true;
                }
                else
                {
                    hasAutoFalse = true;
                }
            }

            if (hasAutoTrue && hasAutoFalse && !autoSimulationConflictWarned)
            {
                autoSimulationConflictWarned = true;
                Debug.LogWarning("[MccSystem] 检测到多个角色的 Config.autoSimulation 配置不一致 AutoSimulation 为系统级开关 任一关闭将暂停全部角色自动模拟");
            }

            AutoSimulation = !hasAutoFalse;
        }

        private static void CaptureSimulationSnapshots()
        {
            simulationCharacters.Clear();
            for (int i = 0; i < Characters.Count; i++)
            {
                MotionCC character = Characters[i];
                if (character != null && character.isActiveAndEnabled)
                {
                    simulationCharacters.Add(character);
                }
            }

            simulationMovers.Clear();
            for (int i = 0; i < Movers.Count; i++)
            {
                MccPhysicsMover mover = Movers[i];
                if (mover != null && mover.isActiveAndEnabled)
                {
                    simulationMovers.Add(mover);
                }
            }
        }

        private static bool AnyCharacterInterpolates(List<MotionCC> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                MotionCC character = list[i];
                if (character != null && character.isActiveAndEnabled && character.Config.interpolate)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
