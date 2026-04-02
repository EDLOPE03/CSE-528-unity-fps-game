using UnityEngine;
using System.Collections;

public class PlayerCharacter : MonoBehaviour 
{
	private int _health;
    CharacterController cc;

    [Header("Hitbox")]
    [SerializeField] private bool enlargeHitbox = true;
    [SerializeField] private float hitboxRadiusScale = 1.35f;
    [SerializeField] private float hitboxHeightScale = 1.15f;

    void Start() 
    {
		_health = 5;
        cc = (CharacterController)GetComponent<CharacterController>();
        ApplyHitboxScale();
        //if (cc.isTrigger)
        //    Debug.Log("Palyer's Character controller is a trigger");
        //else
         //   Debug.Log("Palyer's Character controller is not a trigger");

    }

	public void Hurt(int damage) 
    {
		_health -= damage;
		Debug.Log("Health: " + _health);
        //if (cc.isTrigger)
        //    Debug.Log("Palyer's Character controller is a trigger");
        //else
        //    Debug.Log("Palyer's Character controller is not a trigger");

    }

    private void ApplyHitboxScale()
    {
        if (!enlargeHitbox || cc == null)
            return;

        hitboxRadiusScale = Mathf.Max(1f, hitboxRadiusScale);
        hitboxHeightScale = Mathf.Max(1f, hitboxHeightScale);

        cc.radius *= hitboxRadiusScale;
        cc.height *= hitboxHeightScale;

        // Keep feet planted after changing controller height.
        Vector3 center = cc.center;
        center.y = cc.height * 0.5f;
        cc.center = center;
    }
}
