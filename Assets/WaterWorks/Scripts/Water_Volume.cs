using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Water_Volume : ScriptableRendererFeature
{
    class CustomRenderPass : ScriptableRenderPass
    {
        public RTHandle source;
        private Material _material;

        private RTHandle tempColor;
        private RTHandle tempDepth;

        public CustomRenderPass(Material mat)
        {
            _material = mat;
        }

        public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
        {
            // Allocate temporary RTs
            var desc = cameraTextureDescriptor;
            tempColor = RTHandles.Alloc(desc, name: "_TemporaryColor");
            tempDepth = RTHandles.Alloc(desc, name: "_TemporaryDepth");
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (renderingData.cameraData.cameraType == CameraType.Reflection) return;

            CommandBuffer cmd = CommandBufferPool.Get("WaterVolumePass");

            // Blit usando RTHandles
            CoreUtils.SetRenderTarget(cmd, tempColor);
            Blit(cmd, source, tempColor, _material);

            CoreUtils.SetRenderTarget(cmd, source);
            Blit(cmd, tempColor, source);

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public override void FrameCleanup(CommandBuffer cmd)
        {
            // Liberar RTHandles
            tempColor?.Release();
            tempDepth?.Release();
        }
    }

    [System.Serializable]
    public class _Settings
    {
        public Material material = null;
        public RenderPassEvent renderPass = RenderPassEvent.AfterRenderingSkybox;
    }

    public _Settings settings = new _Settings();
    CustomRenderPass m_ScriptablePass;

    public override void Create()
    {
        if (settings.material == null)
        {
            settings.material = Resources.Load<Material>("Water_Volume");
        }

        m_ScriptablePass = new CustomRenderPass(settings.material);
        m_ScriptablePass.renderPassEvent = settings.renderPass;
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        // Usar cameraColorTarget de URP moderno
        m_ScriptablePass.source = renderer.cameraColorTargetHandle;
        renderer.EnqueuePass(m_ScriptablePass);
    }
}
