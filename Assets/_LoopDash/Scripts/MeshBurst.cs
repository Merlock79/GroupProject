using UnityEngine;
using UnityEngine.Rendering;

internal static class MeshBurst
{
    public static void BreakBlock(GameObject block)
    {
        MeshFilter mesh = block.GetComponent<MeshFilter>();
        Bounds bounds = mesh.GetComponent<MeshRenderer>().bounds;
        const int count = 8;
        ParticleSystem particles = Create(mesh, bounds.center, count);

        for (int i = 0; i < count; i++)
        {
            float angle = (i + 0.5f) * 360f / count;
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.forward) * Vector3.right;
            float size = 0.12f + 0.025f * (i % 3);
            ParticleSystem.EmitParams shard = new ParticleSystem.EmitParams
            {
                position = Vector3.Scale(direction, bounds.extents) * 0.65f,
                velocity = direction * (2.2f + 0.6f * (i % 3)),
                startSize3D = new Vector3(size * 1.6f, size * 0.6f, size),
                rotation = -angle,
                angularVelocity = i % 2 == 0 ? 260f : -260f,
                startLifetime = 0.24f + 0.04f * (i % 3)
            };
            particles.Emit(shard, 1);
        }
    }

    public static void ChangeMode(GameObject prefab, Vector3 position, PlayerMode mode)
    {
        // Use the prefab material so the burst outlives the player's temporary flash material.
        MeshFilter mesh = prefab.GetComponentInChildren<MeshFilter>();
        const int count = 6;
        ParticleSystem particles = Create(mesh, position, count);
        float size = mode == PlayerMode.Ship ? 0.26f : 0.18f;

        for (int i = 0; i < count; i++)
        {
            float angle = 30f + i * 360f / count;
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.forward) * Vector3.right;
            ParticleSystem.EmitParams miniature = new ParticleSystem.EmitParams
            {
                position = direction * 0.38f + Vector3.back * 0.28f,
                velocity = direction * (i % 2 == 0 ? 4.2f : 3.5f),
                startSize3D = Vector3.one * size,
                rotation = mode == PlayerMode.Ship ? -angle : 15f * i,
                angularVelocity = mode == PlayerMode.Ship ? 0f : 160f,
                startLifetime = 0.4f
            };
            particles.Emit(miniature, 1);
        }
    }

    private static ParticleSystem Create(MeshFilter source, Vector3 position, int count)
    {
        GameObject burst = new GameObject("Mesh Burst");
        burst.transform.position = position;
        ParticleSystem particles = burst.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = particles.main;
        main.loop = false;
        main.duration = 0.45f;
        main.maxParticles = count;
        main.startSize3D = true;
        main.stopAction = ParticleSystemStopAction.Destroy;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.enabled = false;
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = false;
        ParticleSystem.SizeOverLifetimeModule shrink = particles.sizeOverLifetime;
        shrink.enabled = true;
        shrink.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0.25f, 1f, 1f, 0f));

        ParticleSystemRenderer renderer = burst.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Mesh;
        renderer.alignment = ParticleSystemRenderSpace.World;
        renderer.mesh = source.sharedMesh;
        renderer.sharedMaterial = source.GetComponent<MeshRenderer>().sharedMaterial;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        particles.Play();
        return particles;
    }
}
