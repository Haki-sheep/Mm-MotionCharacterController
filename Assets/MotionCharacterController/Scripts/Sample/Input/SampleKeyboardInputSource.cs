using UnityEngine;

namespace MotionCharacterController.Samples
{
    /// <summary>
    /// 默认键鼠输入采集源
    /// </summary>
    public sealed class SampleKeyboardInputSource : ISampleCharacterInputSource
    {
        private readonly KeyCode jumpKey;
        private readonly KeyCode crouchKey;

        public SampleKeyboardInputSource(KeyCode jumpKey = KeyCode.Space, KeyCode crouchKey = KeyCode.C)
        {
            this.jumpKey = jumpKey;
            this.crouchKey = crouchKey;
        }

        public SampleCharacterInput SampleInput(ExampleMCharacterCamera characterCamera, Vector3 characterUp)
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            var RawInput = new Vector3(horizontal, 0f, vertical);

            Vector3 moveInput = characterCamera != null
                ? characterCamera.ConvertInputToWorld(RawInput, characterUp)
                : (RawInput.sqrMagnitude > 1f ? RawInput.normalized : RawInput);

            return new SampleCharacterInput
            {
                MoveInput = moveInput,
                JumpDown = Input.GetKeyDown(jumpKey),
                CrouchHeld = Input.GetKey(crouchKey),
            };
        }
    }
}
