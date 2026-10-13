using UnityEngine;

public class Corgi : MonoBehaviour
{
    public Sprite NormalSprite;
    public Sprite DrunkSprite;
    
    private SpriteRenderer corgiSpriteRenderer;
    private bool isDrunk;

    public void Awake()
    {
        corgiSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Move(Vector2 direction)
    {
        // Face the right direction
        FaceCorrectDirection(direction);
        
        Vector2 movement = direction * GameParameters.CorgiMoveSpeed * Time.deltaTime;
        corgiSpriteRenderer.transform.Translate(movement);
        
        corgiSpriteRenderer.transform.position = SpriteTools.ConstrainToScreen(corgiSpriteRenderer);
    }
    
    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Beer")
        {
            GetDrunk();
        }

        if (other.tag == "Bone")
        {
            print("Bone collided");
        }

        if (other.tag == "Pill")
        {
            print("Pill collided");
        }
    }

    private void GetDrunk()
    {
        isDrunk = true;
        ChangeToDrunkSprite();
        // Reverse controls
        // Start timer
        // When timer is done, sober up
    }

    private void ChangeToDrunkSprite()
    {
        corgiSpriteRenderer.sprite = DrunkSprite;
    }
    
    private void FaceCorrectDirection(Vector2 direction) 
    {
        // If moving right
        if (direction.x > 0) 
        {
            corgiSpriteRenderer.flipX = false;
        }
        else if (direction.x < 0)
        {
            corgiSpriteRenderer.flipX = true;
        }
    }
}
