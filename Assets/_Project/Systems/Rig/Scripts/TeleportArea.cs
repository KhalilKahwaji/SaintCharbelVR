using UnityEngine;

namespace SaintCharbel
{
    // Marks a floor the visitor can teleport onto. The object also needs a Collider.
    // Anywhere without a TeleportArea, the visitor can't teleport.
    public class TeleportArea : MonoBehaviour
    {
        // Draws a green outline in the Scene view (not in the game) so you can see the area.
        void OnDrawGizmos()
        {
            Collider area = GetComponent<Collider>();
            if (area == null) return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(area.bounds.center, area.bounds.size);
        }
    }
}
