using Microsoft.Xna.Framework;
using Plazma.Utilities;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections.Generic;

namespace Plazma
{
    public class ParticleType
    {

        #region Fields

        #region Enums

        public enum ColorModes { Static, Choose, Blink, Fade };
        public enum FadeModes { None, Linear, Late, InAndOut };
        public enum RotationModes { None, Random, SameAsDirection };

        #endregion

        #region Static

        /// <summary>
        /// Static list of created particle types
        /// </summary>
        private static List<ParticleType> AllTypes = new List<ParticleType>();

        #endregion

        #region Particle type Values

        /// <summary>
        /// Particle texture
        /// </summary>
        public PTexture Source;
        /// <summary>
        /// If there are multiple textures, this chooses a random one
        /// </summary>
        public RandomChooser<PTexture> SourceChooser;

        /// <summary>
        /// Particle start color
        /// </summary>
        public Color Color;

        public Color Color2;
        
        /// <summary>
        /// The type of the color changing
        /// </summary>
        public ColorModes ColorMode;
        /// <summary>
        /// Particle fading mode
        /// </summary>
        public FadeModes FadeMode;
        /// <summary>
        /// Minimum particle speed
        /// </summary>
        public float SpeedMin;
        /// <summary>
        /// Maximum particle speed
        /// </summary>
        public float SpeedMax;
        /// <summary>
        /// Speed multiplication factor (default 1)
        /// </summary>
        public float SpeedMultiplier=1;
        /// <summary>
        /// Speed acceleration
        /// </summary>
        public Vector2 Acceleration = Vector2.Zero;
        /// <summary>
        /// Particle moving friction
        /// </summary>
        public float Friction;
        /// <summary>
        /// Moving direction angle (0 - right, 90 - down, 180 - left, 270 - up)
        /// </summary>
        public float Direction;
        /// <summary>
        /// Moving direction range (in angles)
        /// </summary>
        public float DirectionRange;
        /// <summary>
        /// Minimum particle lifetime (in seconds)
        /// </summary>
        public float LifeMin;
        /// <summary>
        /// Maximum particle lifetime (in seconds)
        /// </summary>
        public float LifeMax;
        /// <summary>
        /// Default size of the particle
        /// </summary>
        public float Size;
        /// <summary>
        /// Size variation range
        /// </summary>
        public float SizeRange;
        /// <summary>
        /// Minimum particle spin angle
        /// </summary>
        public float SpinMin;
        /// <summary>
        /// Maximum particle spin angle
        /// </summary>
        public float SpinMax;
        /// <summary>
        /// Can the particle spin in opposite direction
        /// </summary>
        public bool SpinFlippedChance;
        /// <summary>
        /// Particle rotation type
        /// </summary>
        public RotationModes RotationMode;
        /// <summary>
        /// Should the particle shrink during lifetime
        /// </summary>
        public bool ScaleOut;
        /// <summary>
        /// Should the particle use delta time for movement and updating
        /// </summary>
        public bool UseActualDeltaTime;
        
        #endregion

        #endregion

        #region Constructors

        public ParticleType()
        {
            Color = Color2 = Color.White;
            ColorMode = ColorModes.Static;
            FadeMode = FadeModes.None;
            SpeedMin = SpeedMax = 1;
            SpeedMultiplier = 1;
            Acceleration = Vector2.Zero;
            Friction = 0f;
            Direction = DirectionRange = 0;
            LifeMin = LifeMax = 1;
            Size = 2;
            SizeRange = 0;
            SpinMin = SpinMax = 0;
            SpinFlippedChance = false;
            RotationMode = RotationModes.None;

            AllTypes.Add(this);
        }

        public ParticleType(ParticleType copyFrom)
        {
            Source = copyFrom.Source;
            SourceChooser = copyFrom.SourceChooser;
            Color = copyFrom.Color;
            Color2 = copyFrom.Color2;
            ColorMode = copyFrom.ColorMode;
            FadeMode = copyFrom.FadeMode;
            SpeedMin = copyFrom.SpeedMin;
            SpeedMax = copyFrom.SpeedMax;
            SpeedMultiplier = copyFrom.SpeedMultiplier;
            Acceleration = copyFrom.Acceleration;
            Friction = copyFrom.Friction;
            Direction = copyFrom.Direction;
            DirectionRange = copyFrom.DirectionRange;
            LifeMin = copyFrom.LifeMin;
            LifeMax = copyFrom.LifeMax;
            Size = copyFrom.Size;
            SizeRange = copyFrom.SizeRange;
            RotationMode = copyFrom.RotationMode;
            SpinMin = copyFrom.SpinMin;
            SpinMax = copyFrom.SpinMax;
            SpinFlippedChance = copyFrom.SpinFlippedChance;
            ScaleOut = copyFrom.ScaleOut;
            UseActualDeltaTime = copyFrom.UseActualDeltaTime;

            AllTypes.Add(this);
        }

        #endregion

        #region Create functions

        /// <summary>
        /// Creates a particle with the given preset values.
        /// </summary>
        /// <param name="particle">The particle reference to copy data to</param>
        /// <param name="position">The starting position of the particle</param>
        /// <returns>The changed particle</returns>
        public Particle Create(ref Particle particle, Vector2 position)
        {
            return Create(ref particle, position, Direction);
        }

        /// <summary>
        /// Creates a particle with the given preset values.
        /// </summary>
        /// <param name="particle">The particle reference to copy data to</param>
        /// <param name="position">The starting position of the particle</param>
        /// <param name="color">The color of the particle</param>
        /// <returns>The changed particle</returns>
        public Particle Create(ref Particle particle, Vector2 position, Color color)
        {
            return Create(ref particle, null, position, Direction, color);
        }

        /// <summary>
        /// Creates a particle with the given preset values.
        /// </summary>
        /// <param name="particle">The particle reference to copy data to</param>
        /// <param name="position">The starting position of the particle</param>
        /// <param name="direction">The moving direction (angle) of the particle (0 - right, 90 - down, 180 - left, 270 - up)</param>
        /// <returns>The changed particle</returns>
        public Particle Create(ref Particle particle, Vector2 position, float direction)
        {
            return Create(ref particle, null, position, direction, Color);
        }

        /// <summary>
        /// Creates a particle with the given preset values.
        /// </summary>
        /// <param name="particle">The particle reference to copy data to</param>
        /// <param name="position">The starting position of the particle</param>
        /// <param name="color">The color of the particle</param>
        /// <param name="direction">The moving direction (angle) of the particle (0 - right, 90 - down, 180 - left, 270 - up)</param>
        /// <returns>The changed particle</returns>
        public Particle Create(ref Particle particle, Vector2 position, Color color, float direction)
        {
            return Create(ref particle, null, position, direction, color);
        }


        /// <summary>
        /// Creates a particle with the given preset values.
        /// </summary>
        /// <param name="particle">The particle reference to copy data to</param>
        /// <param name="entity">The tracking entity</param>
        /// <param name="position">The starting position of the particle</param>
        /// <param name="direction">The moving direction (angle) of the particle (0 - right, 90 - down, 180 - left, 270 - up)</param>
        /// <param name="color">The color of the particle</param>
        /// <returns>The changed particle</returns>
        public Particle Create(ref Particle particle, Entity entity, Vector2 position, float direction, Color color)
        {
            particle.Track = entity;
            particle.Type = this;
            particle.Active = true;
            particle.Position = position;

            // source texture
            if (SourceChooser != null)
                particle.Source = SourceChooser.Choose();
            else if (Source != null)
                particle.Source = Source;
            else
                particle.Source = Draw.Particle;

            // size
            if (SizeRange != 0)
                particle.StartSize = particle.Size = Size - SizeRange * .5f + Calc.Random.NextFloat(SizeRange);
            else
                particle.StartSize = particle.Size = Size;

            // color
            if (ColorMode == ColorModes.Choose)
                particle.StartColor = particle.Color = Calc.Random.Choose(color, Color2);
            else
                particle.StartColor = particle.Color = color;

            // speed / direction
            var moveDirection = direction - DirectionRange / 2 + Calc.Random.NextFloat() * DirectionRange;
            moveDirection *= Calc.DegToRad;
            particle.Speed = Calc.AngleToVector(moveDirection, Calc.Random.Range(SpeedMin, SpeedMax));

            // life
            particle.StartLife = particle.Life = Calc.Random.Range(LifeMin, LifeMax);

            // rotation
            if (RotationMode == RotationModes.Random)
                particle.Rotation = Calc.Random.NextAngle();
            else if (RotationMode == RotationModes.SameAsDirection)
                particle.Rotation = moveDirection;
            else
                particle.Rotation = 0;

            // spin
            particle.Spin = Calc.Random.Range(SpinMin, SpinMax);
            if (SpinFlippedChance)
                particle.Spin *= Calc.Random.Choose(1, -1);

            return particle;
        }

        #endregion

    }
}
