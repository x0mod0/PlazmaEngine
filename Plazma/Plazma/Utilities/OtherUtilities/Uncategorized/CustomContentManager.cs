using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Plazma.Utilities.OtherUtilities.Uncategorized
{
    /// <summary>
    /// Custom content manager
    /// </summary>
    public class CContentManager : ContentManager
    {

        #region Fields

        #region Variables

        List<IDisposable> _dispAssets;

        #endregion

        #region Properties

        public List<IDisposable> DisposableAssets
        {
            get { return _dispAssets; }
        }


        #endregion

        #endregion

        #region Ctors

        public CContentManager() : this(Base.Instance.Services, Base.Instance.Content.RootDirectory) { }

        public CContentManager(IServiceProvider serviceProvider) : this(serviceProvider, Base.Instance.Content.RootDirectory)
        {
        }

        public CContentManager(IServiceProvider serviceProvider, string rootDirectory) : base(serviceProvider, rootDirectory)
        {
            _dispAssets = new List<IDisposable>();
        }

        #endregion

        #region Loading assets

        /// <summary>
        /// Checks whether there is a given asset. If there isn't, default type value is returned.
        /// </summary>
        /// <typeparam name="T">The type of the asset</typeparam>
        /// <param name="assetName">The name of the asset</param>
        public T TryLoad<T>(string assetName)
        {
            try
            {
                var asset = Load<T>(assetName);
                return asset;
            }
            catch
            {
                return default;
            }
        }

        /// <summary>
        /// Loads a Texture2D either from xnb or directly from a png/jpg. Note that xnb files should not contain the .xnb file
        /// extension or be preceded by "Content" in the path. png/jpg files should have the file extension and have an absolute
        /// path or a path starting with "Content".
        /// </summary>
        public Texture2D LoadTexture(string name, bool premultiplyAlpha = false)
        {
            // no file extension. Assumed to be an xnb so let ContentManager load it
            if (string.IsNullOrEmpty(Path.GetExtension(name)))
                return Load<Texture2D>(name);

            if (LoadedAssets.TryGetValue(name, out var asset))
            {
                if (asset is Texture2D tex)
                    return tex;
            }

            using (var stream = Path.IsPathRooted(name) ? File.OpenRead(name) : TitleContainer.OpenStream(name))
            {
                var texture = premultiplyAlpha ? CustUtils.TextureFromStreamPreMultiplied(stream) : Texture2D.FromStream(Base.Instance.GraphicsDevice, stream);
                texture.Name = name;
                LoadedAssets[name] = texture;
                DisposableAssets.Add(texture);

                return texture;
            }
        }

        /// <summary>
        /// Loads an asset on a background thread with optional callback for when it is loaded. 
        /// The callback will occur on the main thread.
        /// </summary>
        /// <param name="assetName">Asset name.</param>
        /// <param name="onLoaded">On loaded.</param>
        /// <typeparam name="T">The 1st type parameter.</typeparam>
        public void LoadAsync<T>(string assetName, Action<T> onLoaded = null)
        {
            var syncContext = SynchronizationContext.Current;
            Task.Run(() =>
            {
                var asset = Load<T>(assetName);

                // if we have a callback do it on the main thread
                if (onLoaded != null)
                {
                    syncContext.Post(d => { onLoaded(asset); }, null);
                }
            });
        }

        /// <summary>
        /// Loads a group of assets on a background thread with optional callback for when it is loaded
        /// </summary>
        /// <param name="assetNames">Asset names.</param>
        /// <param name="onLoaded">On loaded.</param>
        /// <typeparam name="T">The 1st type parameter.</typeparam>
        public void LoadAsync<T>(string[] assetNames, Action onLoaded = null)
        {
            var syncContext = SynchronizationContext.Current;
            Task.Run(() =>
            {
                for (var i = 0; i < assetNames.Length; i++)
                    Load<T>(assetNames[i]);

                // if we have a callback do it on the main thread
                if (onLoaded != null)
                {
                    syncContext.Post(d => { onLoaded(); }, null);
                }
            });
        }

        #endregion

        #region Unloading assets

        /// <summary>
        /// Removes assetName from LoadedAssets and Disposes of it.
        /// </summary>
        /// <param name="assetName">Asset name.</param>
        /// <typeparam name="T">The 1st type parameter.</typeparam>
        public void UnloadAsset<T>(string assetName) where T : class, IDisposable
        {
            if (IsAssetLoaded(assetName))
            {
                try
                {
                    // first fetch the actual asset. we already know its loaded so we'll grab it directly
                    var assetToRemove = LoadedAssets[assetName];
                    for (var i = 0; i < DisposableAssets.Count; i++)
                    {
                        // see if the asset is disposeable. If so, find and dispose of it.
                        var typedAsset = DisposableAssets[i] as T;
                        if (typedAsset != null && typedAsset == assetToRemove)
                        {
                            typedAsset.Dispose();
                            DisposableAssets.RemoveAt(i);
                            break;
                        }
                    }

                    LoadedAssets.Remove(assetName);
                }
                catch (Exception e)
                {
                    ErrorLogger.WriteAndOpen("Could not unload asset " + assetName + ". " + e + "");
                }
            }
        }

        #endregion

        #region Other

        public bool IsAssetLoaded(string assetName) => LoadedAssets.ContainsKey(assetName);

        public string GetPathForLoadedAsset(object asset)
        {
            if (LoadedAssets.ContainsValue(asset))
            {
                foreach (var kv in LoadedAssets)
                {
                    if (kv.Value == asset)
                        return kv.Key;
                }
            }
            return null;
        }

        internal string LogLoadedAssets()
        {
            var builder = new StringBuilder();
            foreach (var asset in LoadedAssets.Keys)
                builder.AppendFormat("{0}: ({1})\n", asset, LoadedAssets[asset].GetType().Name);

            return builder.ToString();
        }

        #endregion

    }

}
