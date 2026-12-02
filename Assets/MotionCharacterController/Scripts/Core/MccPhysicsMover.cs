using UnityEngine;

namespace MotionCharacterController
{
    [RequireComponent(typeof(Rigidbody))]
    public class MccPhysicsMover : MonoBehaviour
    {
        [SerializeField]
        private bool moveWithPhysics = true;

        private IMover moverController;
        private Vector3 transientPosition;
        private Quaternion transientRotation = Quaternion.identity;
        private Vector3 initialSimulationPosition;
        private Quaternion initialSimulationRotation = Quaternion.identity;
        private Vector3 initialTickPosition;
        private Quaternion initialTickRotation = Quaternion.identity;

        public Rigidbody Rigidbody { get; private set; }
        public Vector3 Velocity { get; private set; }
        public Vector3 AngularVelocity { get; private set; }
        public Vector3 TransientPosition => transientPosition;
        public Quaternion TransientRotation => transientRotation;
        public Vector3 InitialTickPosition => initialTickPosition;
        public Quaternion InitialTickRotation => initialTickRotation;

        private void Reset()
        {
            ValidateData();
        }

        private void OnValidate()
        {
            ValidateData();
        }

        private void Awake()
        {
            InitComponents();
            SyncTransientFromRigidbody();
        }

        private void OnEnable()
        {
            SyncTransientFromRigidbody();
            MccSystem.RegisterMover(this);
        }

        private void OnDisable()
        {
            MccSystem.UnregisterMover(this);
        }

        private void ValidateData()
        {
            Rigidbody = GetComponent<Rigidbody>();
            Rigidbody.isKinematic = true;
            Rigidbody.interpolation = RigidbodyInterpolation.None;
            Rigidbody.maxAngularVelocity = Mathf.Infinity;
            Rigidbody.maxDepenetrationVelocity = Mathf.Infinity;
        }

        /// <summary>
        /// 初始化组件引用
        /// </summary>
        private void InitComponents()
        {
            ValidateData();
            moverController = GetComponent<IMover>();
        }

        /// <summary>
        /// 从刚体同步初始瞬时与插值位姿
        /// </summary>
        private void SyncTransientFromRigidbody()
        {
            if (Rigidbody == null)
            {
                ValidateData();
            }

            transientPosition = Rigidbody.position;
            transientRotation = Rigidbody.rotation.normalized;
            initialSimulationPosition = transientPosition;
            initialSimulationRotation = transientRotation;
            initialTickPosition = transientPosition;
            initialTickRotation = transientRotation;
        }

        /// <summary>
        /// 模拟前记录插值起点 并在受控插值时复位逻辑位姿
        /// </summary>
        /// <param name="interpolate">是否处于插值管线</param>
        internal void PreSimulationTick(bool interpolate)
        {
            initialTickPosition = transientPosition;
            initialTickRotation = transientRotation;

            if (moverController != null && interpolate)
            {
                transform.SetPositionAndRotation(transientPosition, transientRotation);
                Rigidbody.position = transientPosition;
                Rigidbody.rotation = transientRotation;
            }
        }

        internal void VelocityUpdate(float deltaTime)
        {
            initialSimulationPosition = transientPosition;
            initialSimulationRotation = transientRotation;

            if (moverController != null)
            {
                moverController.UpdateMovement(out transientPosition, out transientRotation, deltaTime);
                transientRotation = transientRotation.normalized;
            }
            else
            {
                transientPosition = transform.position;
                transientRotation = transform.rotation.normalized;
            }

            if (deltaTime <= 0f)
            {
                Velocity = Vector3.zero;
                AngularVelocity = Vector3.zero;
                return;
            }

            Velocity = (transientPosition - initialSimulationPosition) / deltaTime;
            Quaternion deltaRotation = transientRotation * Quaternion.Inverse(initialSimulationRotation);
            deltaRotation.ToAngleAxis(out float angle, out Vector3 axis);
            if (angle > 180f)
            {
                angle -= 360f;
            }

            AngularVelocity = axis.sqrMagnitude > 0f ? axis.normalized * (angle * Mathf.Deg2Rad / deltaTime) : Vector3.zero;
        }

        /// <summary>
        /// 在角色阶段2前应用逻辑位姿 供后续物理扫掠对齐平台新位置
        /// </summary>
        internal void ApplySimulationPose()
        {
            transform.SetPositionAndRotation(transientPosition, transientRotation);
            Rigidbody.position = transientPosition;
            Rigidbody.rotation = transientRotation;
        }

        /// <summary>
        /// 提交物理移动器到 PhysX 物理步
        /// </summary>
        internal void CommitMovement()
        {
            if (moveWithPhysics)
            {
                Rigidbody.position = initialTickPosition;
                Rigidbody.rotation = initialTickRotation;
                Rigidbody.MovePosition(transientPosition);
                Rigidbody.MoveRotation(transientRotation);
            }
            else
            {
                transform.SetPositionAndRotation(transientPosition, transientRotation);
                Rigidbody.position = transientPosition;
                Rigidbody.rotation = transientRotation;
            }
        }

        /// <summary>
        /// 渲染帧与角色同步插值显示位姿
        /// </summary>
        /// <param name="factor">插值系数</param>
        internal void InterpolationUpdate(float factor)
        {
            if (moverController == null)
            {
                return;
            }

            transform.SetPositionAndRotation(
                Vector3.Lerp(initialTickPosition, transientPosition, factor),
                Quaternion.Slerp(initialTickRotation, transientRotation, factor));
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
            Rigidbody.position = position;
            initialSimulationPosition = position;
            initialTickPosition = position;
            transientPosition = position;
        }

        public void SetRotation(Quaternion rotation)
        {
            Quaternion normalized = rotation.normalized;
            transform.rotation = normalized;
            Rigidbody.rotation = normalized;
            initialSimulationRotation = normalized;
            initialTickRotation = normalized;
            transientRotation = normalized;
        }

        public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            Quaternion normalized = rotation.normalized;
            transform.SetPositionAndRotation(position, normalized);
            Rigidbody.position = position;
            Rigidbody.rotation = normalized;
            initialSimulationPosition = position;
            initialSimulationRotation = normalized;
            initialTickPosition = position;
            initialTickRotation = normalized;
            transientPosition = position;
            transientRotation = normalized;
        }

        public MccPhysicsMoverState GetState()
        {
            return new MccPhysicsMoverState
            {
                Position = transientPosition,
                Rotation = transientRotation,
                Velocity = Velocity,
                AngularVelocity = AngularVelocity,
            };
        }

        public void ApplyState(MccPhysicsMoverState state)
        {
            SetPositionAndRotation(state.Position, state.Rotation);
            Velocity = state.Velocity;
            AngularVelocity = state.AngularVelocity;
        }
    }

    public struct MccPhysicsMoverState
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Velocity;
        public Vector3 AngularVelocity;
    }
}
