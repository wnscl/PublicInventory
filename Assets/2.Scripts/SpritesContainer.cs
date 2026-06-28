using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class SpritesContainer : Singleton<SpritesContainer>
{
    public SerializedDictionary<string, Sprite> spritesAll = new SerializedDictionary<string, Sprite>();

    public Sprite GetSprite(string spriteName)
    {
        bool result = spritesAll.TryGetValue(spriteName, out Sprite newSprite);
        return newSprite;
    }
}
