using Microsoft.Xna.Framework;
using Plazma.Interfaces;
using Plazma.Utilities;
using Plazma.Utilities.MathUtils;
using System;
using System.Linq;

namespace Plazma
{
    public class ParticleSystem : Entity, IScenelessObject
    {

        #region Fields

        private Particle[] particles;
        private int nextSlot;
        private bool selfDestructOnComplete;

        public bool isPaused = false;

        #endregion
        
        #region Constructors

        /// <summary>
        /// Create a Particle system emmitor at a given depth, with a max number of particles
        /// the system can handle.
        /// </summary>
        /// <param name="depth">The depth of the emitter (negative number means above)</param>
        /// <param name="maxParticles">The maximum number of particles that can this particle system render</param>
        /// <param name="autoDestruct">Destroy the particle system once all the particles are complete</param>
        public ParticleSystem(int depth, int maxParticles, bool autoDestruct=true)
            : base()
        {
            particles = new Particle[maxParticles];
            Depth = depth;
            selfDestructOnComplete = autoDestruct;
        }

        #endregion

        #region Overriden behaviours

        public override void Render()
        {
            if (isPaused)
                return;

            Render(1);
        }

        public void Render(float alpha)
        {
            if (isPaused)
                return;

            RenderParticles(alpha);
        }

        private void RenderParticles(float alpha)
        {
            foreach (var p in particles)
                if (p.Active)
                    p.Render(alpha);
        }

        public override void Update()
        {
            if (isPaused)
                return;

            UpdateParticles();
        }

        private void UpdateParticles()
        {
            for (int i = 0; i < particles.Length; i++)
                if (particles[i].Active)
                    particles[i].Update();

            if (selfDestructOnComplete)
            {
                int dead = particles.Where((Particle p) => !p.Active).Count();
                if (dead == particles.Length)
                {
                    particles = new Particle[0];
                    RemoveSelf();
                    if (IsSceneless())
                        Base.ScenelessManager.Remove(this);
                }
            }
        }

        #endregion

        #region Functions

        #region Clearing

        public void Clear()
        {
            for (int i = 0; i < particles.Length; i++)
                particles[i].Active = false;
        }

        public void ClearRect(Rectangle rect, bool inside)
        {
            for (int i = 0; i < particles.Length; i++)
            {
                var pos = particles[i].Position;
                var isInside = (pos.X > rect.Left && pos.Y > rect.Top && pos.X < rect.Right && pos.Y < rect.Bottom);

                if (isInside == inside)
                    particles[i].Active = false;
            }
        }

        /*
        internal void UnClean()
        {
            for (int i = 0; i < particles.Length; i++)
                particles[i].Active = true;
        }
        */

        #endregion

        #region Emitting

        public void Emit(ParticleType type, Vector2 position)
        {
            type.Create(ref particles[nextSlot], position);
            nextSlot = (nextSlot + 1) % particles.Length;
        }

        public void Emit(ParticleType type, Vector2 position, float direction)
        {
            type.Create(ref particles[nextSlot], position, direction);
            nextSlot = (nextSlot + 1) % particles.Length;
        }

        public void Emit(ParticleType type, Vector2 position, Color color)
        {
            type.Create(ref particles[nextSlot], position, color);
            nextSlot = (nextSlot + 1) % particles.Length;
        }

        public void Emit(ParticleType type, Vector2 position, Color color, float direction)
        {
            type.Create(ref particles[nextSlot], position, color, direction);
            nextSlot = (nextSlot + 1) % particles.Length;
        }

        public void Emit(ParticleType type, int amount, Vector2 position, Vector2 positionRange)
        {
            for (int i = 0; i < amount; i++)
                Emit(type, Calc.Random.Range(position - positionRange, position + positionRange));
        }

        public void Emit(ParticleType type, int amount, Vector2 position, Vector2 positionRange, float direction)
        {
            for (int i = 0; i < amount; i++)
                Emit(type, Calc.Random.Range(position - positionRange, position + positionRange), direction);
        }

        public void Emit(ParticleType type, int amount, Vector2 position, Vector2 positionRange, Color color)
        {
            for (int i = 0; i < amount; i++)
                Emit(type, Calc.Random.Range(position - positionRange, position + positionRange), color);
        }

        public void Emit(ParticleType type, int amount, Vector2 position, Vector2 positionRange, Color color, float direction)
        {
            for (int i = 0; i < amount; i++)
                Emit(type, Calc.Random.Range(position - positionRange, position + positionRange), color, direction);
        }

        public void Emit(ParticleType type, Entity track, int amount, Vector2 position, Vector2 positionRange, float direction)
        {
            for (int i = 0; i < amount; i++)
            {
                type.Create(ref particles[nextSlot], track, Calc.Random.Range(position - positionRange, position + positionRange), direction, type.Color);
                nextSlot = (nextSlot + 1) % particles.Length;
            }
        }

        #endregion

        #region Other

        /// <summary>
        /// Simulate emmision of particles for a duration, on intervals
        /// </summary>
        /// <param name="duration">The duration of the simulation (in seconds)</param>
        /// <param name="interval">Simulate emmision after intervals (in seconds)</param>
        public void Simulate(float duration, float interval, Action<ParticleSystem> emitter)
        {
            var delta = 0.016f;
            for (float time = 0f; time < duration; time += delta)
            {
                if ((int)((time - delta) / interval) < (int)(time / interval))
                    emitter(this);

                for (int i = 0; i < particles.Length; i++)
                    if (particles[i].Active)
                        particles[i].Update(delta);
            }
        }

        public void Add(Particle particle)
        {
            particles[nextSlot] = particle;
            nextSlot = (nextSlot + 1) % particles.Length;
        }


        #endregion

        #endregion
       
        #region Sceneless object methods

        public void BeforeGlobalUpdate()
        {
        }

        public void AfterGlobalUpdate()
        {
            // If scene was changed and system is added as sceneless, remove from scene.
            if (Scene != Base.SceneManager.CurrentScene)
                Base.ScenelessManager.Remove(this);
        }

        public void OnAddedToSystem()
        {
            // If sceneless, add this to the current scene so we can draw to it
            Base.SceneManager.CurrentScene.Add(this);
        }

        public void OnRemovedFromSystem()
        {
            // When removed from Sceneless manager, remove from the scene as well (if there)
            Base.SceneManager.CurrentScene.Remove(this);
        }

        #endregion

    }
}
