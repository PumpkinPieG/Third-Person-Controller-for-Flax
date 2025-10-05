using System;
using FlaxEngine;

namespace ThirdPersonController
{
    /// <summary>
    /// The sample game plugin.
    /// </summary>
    /// <seealso cref="FlaxEngine.GamePlugin" />
    public class ThirdPersonController : GamePlugin
    {
        /// <inheritdoc />
        public ThirdPersonController()
        {
            _description = new PluginDescription
            {
                Name = "Third Person Controller",
                Category = "Other",
                Author = "PumpkinPie",
                AuthorUrl = null,
                HomepageUrl = null,
                RepositoryUrl = "https://github.com/FlaxEngine/ThirdPersonController",
                Description = "This is an example plugin project.",
                Version = new Version(1, 0),
                IsAlpha = false,
                IsBeta = false,
            };
        }

        /// <inheritdoc />
        public override void Initialize()
        {
            base.Initialize();

            Debug.Log("Hello from plugin code!");
        }

        /// <inheritdoc />
        public override void Deinitialize()
        {
            // Use it to cleanup data

            base.Deinitialize();
        }
    }
}
