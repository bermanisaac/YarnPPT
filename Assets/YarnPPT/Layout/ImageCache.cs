using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "ImageCache", menuName = "Scriptable Objects/ImageCache")]
public class ImageCache : ScriptableObject
{
    [SerializeField] private List<Sprite> _spritesSource;


    private Dictionary<string, Sprite> _sprites;
    public Dictionary<string, Sprite> Sprites
    {
        get
        {
            if (_sprites == null)
            {
                _sprites = _spritesSource.ToDictionary(s => s.name);
            }
            return _sprites;
        }
    }
}
