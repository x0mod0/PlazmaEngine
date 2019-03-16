using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Plazma.Components;
using Plazma.Utilities;
using Plazma.Utilities.MathUtils;

namespace Plazma
{
    public class ParticleEmitter : Component
    {

        #region Fields

        public enum EmitType { IntervalEmit = 1, ManualEmit };

        /// <summary>
        /// The particle system that is being used
        /// </summary>
        public ParticleSystem System { get; private set; }
        /// <summary>
        /// The particle type that is being used
        /// </summary>
        public ParticleType Type { get; private set; }

        /// <summary>
        /// The entity the particles are following
        /// </summary>
        public Entity Track;
        /// <summary>
        /// How often should particles be emitted
        /// </summary>
        public float Interval;
        /// <summary>
        /// Local offset from the parent position
        /// </summary>
        public Vector2 Position;
        /// <summary>
        /// The +- range in which the particles will be emitted
        /// </summary>
        public Vector2 Range;
        /// <summary>
        /// The number of particles that are being emitted each interval
        /// </summary>
        public int Amount;
        /// <summary>
        /// The facing direction of the particles
        /// </summary>
        public float? Direction;

        private float timer = 0f;
        private bool dontIntervalEmit = false;
        #endregion

        #region Constructors

        /// <summary>
        /// Creates an emitter based on the provided particlee system and type.
        /// </summary>
        /// <param name="system">The particle system containing the depth and the max number of particles</param>
        /// <param name="type">The type of each particle</param>
        public ParticleEmitter(ParticleSystem system, ParticleType type) : base(true, false)
        {
            System = system;
            Type = type;
            Position = Vector2.Zero; // At parent center
            Range = new Vector2(10,10); // Inside range of +- (10,10)
            Amount = 5; // 5 particles per interval
            Interval = 0.5f; // create every half second
        }

        /// <summary>
        /// Creates an emitter based on the provided particlee system and type.
        /// </summary>
        /// <param name="system">The particle system containing the depth and the max number of particles</param>
        /// <param name="type">The type of each particle</param>
        /// <param name="position">Local offset from the entity this is attached to</param>
        /// <param name="range">The +- range from the current position inside which the particles may occur</param>
        /// <param name="amount">How many particles will be created at each interval</param>
        /// <param name="interval">The refresh rate of the emitter (in seconds)</param>
        public ParticleEmitter(ParticleSystem system, ParticleType type, Vector2 position, Vector2 range, int amount, float interval) : base(true, false)
        {
            System = system;
            Type = type;
            Position = position;
            Range = range;
            Amount = amount;
            Interval = interval;
        }

        /// <summary>
        /// Creates an emitter based on the provided particlee system and type.
        /// </summary>
        /// <param name="system">The particle system containing the depth and the max number of particles</param>
        /// <param name="type">The type of each particle</param>
        /// <param name="position">Local offset from the entity this is attached to</param>
        /// <param name="range">The +- range from the current position inside which the particles may occur</param>
        /// <param name="direction">The pointing direction of the particles (orientation) in angles degrees</param>
        /// <param name="amount">How many particles will be created at each interval</param>
        /// <param name="interval">The refresh rate of the emitter (in seconds)</param>
        public ParticleEmitter(ParticleSystem system, ParticleType type, Vector2 position, Vector2 range, float direction, int amount, float interval)
            : this(system, type, position, range, amount, interval)
        {
            Direction = Calc.DegToRad*direction;
        }

        /// <summary>
        /// Creates an emitter based on the provided particlee system and type.
        /// </summary>
        /// <param name="system">The particle system containing the depth and the max number of particles</param>
        /// <param name="type">The type of each particle</param>
        /// <param name="track">Entity which it is following</param>
        /// <param name="position">Local offset from the entity this is attached to</param>
        /// <param name="range">The +- range from the current position inside which the particles may occur</param>
        /// <param name="direction">The pointing direction of the particles (orientation) in angles degrees</param>
        /// <param name="amount">How many particles will be created at each interval</param>
        /// <param name="interval">The refresh rate of the emitter (in seconds)</param>
        public ParticleEmitter(ParticleSystem system, ParticleType type, Entity track, Vector2 position, Vector2 range, float direction, int amount, float interval)
            : this(system, type, position, range, amount, interval)
        {
            Direction = Calc.DegToRad*direction;
            Track = track;
        }

        #endregion

        #region Overriden Behaviours

        public override void EntityAdded(Scene scene)
        {
            base.EntityAdded(scene);
            Entity.Scene.Add(System);
        }

        public override void EntityRemoved(Scene scene)
        {
            Entity.Scene.Remove(System);
            base.EntityRemoved(scene);
        }

        public override void Update()
        {
            if (dontIntervalEmit)
                return;

            timer -= Base.DeltaTime;
            if (timer <= 0)
            {
                timer = Interval;
                Emit();
            }
        }

        #endregion

        #region Functions

        /// <summary>
        /// Sets the type of the emission of particles
        /// </summary>
        /// <param name="emitType">The emission type</param>
        public void SetEmitType(EmitType emitType)
        {
            switch (emitType)
            {
                case EmitType.IntervalEmit:
                    dontIntervalEmit = false;
                    break;
                case EmitType.ManualEmit:
                    dontIntervalEmit = true;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Emits a temporary stream of particles lasting the max specified amount
        /// </summary>
        public void SimulateCycle()
        {
            if (Type.LifeMax != 0)
                Simulate(Type.LifeMax);
        }

        /// <summary>
        /// Emits a temporary stream of particles that is destroyed after the given duration
        /// </summary>
        /// <param name="duration">The duration of the simulation in frames</param>
        public void Simulate(float duration)
        {
            UnPause();
            var steps = duration / Interval;
            for (var i = 0; i < steps; i++)
            {
                for (int j = 0; j < Amount; j++)
                {
                    // create the particle
                    var particle = new Particle();
                    var pos = Entity.Position + Position + Calc.Random.Range(-Range, Range);
                    if (Direction.HasValue)
                        particle = Type.Create(ref particle, pos, Direction.Value);
                    else
                        particle = Type.Create(ref particle, pos);
                    particle.Track = Track;

                    // simulate for a duration
                    var simulateFor = duration - Interval * i;
                    if (particle.SimulateFor(simulateFor))
                        System.Add(particle);
                }
            }
        }

        /// <summary>
        /// Starts streaming particles
        /// </summary>
        public void Emit()
        {
            UnPause();

            if (Direction.HasValue)
                System.Emit(Type, Amount, Entity.Position + Position, Range, Direction.Value);
            else
                System.Emit(Type, Amount, Entity.Position + Position, Range);
        }

        public void Pause()
        {
            System.isPaused = true;
        }

        public void UnPause()
        {
            System.isPaused = false;
        }

        #endregion

    }
}
