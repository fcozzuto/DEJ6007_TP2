using UnityEngine;

public class CrystalHealthDisplay : HealthDisplay
{
    [System.Serializable]
    private class CrystalPiece
    {
        public GameObject intact;
        public GameObject broken;
    }

    [SerializeField] private CrystalPiece[] pieces = new CrystalPiece[5];

    public override void SetHealth(float current, float maximum)
    {
        if (maximum <= 0f || pieces == null)
            return;

        for (int i = 0; i < pieces.Length; i++)
        {
            if (pieces[i] == null)
                continue;

            float breakAtHP = maximum * (pieces.Length - 1 - i) / pieces.Length;

            bool isBroken = current <= breakAtHP;

            if (pieces[i].intact != null)
                pieces[i].intact.SetActive(!isBroken);

            if (pieces[i].broken != null)
                pieces[i].broken.SetActive(isBroken);
        }
    }
}