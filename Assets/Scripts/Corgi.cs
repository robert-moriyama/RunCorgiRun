using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Corgi : MonoBehaviour
{
    public UI UI;
    public Game Game;
    public Sounds Sounds;
    public ParticleSystem BubbleParticles;
    
    public Sprite NormalSprite;
    public Sprite DrunkSprite;
    
    private SpriteRenderer corgiSpriteRenderer;
    private Coroutine soberUpCoroutine;
    private bool isDrunk = false;
    private bool isPlastered = false;

    private int randomMoveCounter = 0;
    private int lastRandomDirection = 0;

    public void Awake()
    {
        corgiSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Update()
    {
        if (isPlastered)
        {
            MoveRandomly();
        }
    }

    public void Reset()
    {
        isPlastered = false;
        isDrunk = false;
        ChangeToNormalSprite();
        corgiSpriteRenderer.flipX = false;
        transform.position = Vector3.zero;
    }

    private void MoveRandomly()
    {
        int direction = lastRandomDirection;
        
        if (randomMoveCounter == 0)
        {
            // Pick a new direction
            direction = UnityEngine.Random.Range(0, 4);
            randomMoveCounter = UnityEngine.Random.Range(GameParameters.RandomMoveCounterMinimumFramesToWait, GameParameters.RandomMoveCounterMaximumFramesToWait);
            lastRandomDirection = direction;
        }

        switch (direction)
        {
            case 0:
                Move(new Vector2(1, 0));
                break;
            case 1:
                Move(new Vector2(-1, 0));
                break;
            case 2:
                Move(new Vector2(0, 1));
                break;
            case 3:
                Move(new Vector2(0, -1));
                break;
        }
        
        randomMoveCounter--;
    }

    public void MoveManually(Vector2 direction)
    {
        if (!Game.IsPlaying())
        {
            return;
        }
        
        if (isPlastered)
        {
            return;
        }
        
        Move(direction);
    }
    
    public void Move(Vector2 direction)
    {
        direction = ApplyDrunkenness(direction);
        
        FaceCorrectDirection(direction);
        
        Vector2 movement = direction * GameParameters.CorgiMoveSpeed * Time.deltaTime;
        corgiSpriteRenderer.transform.Translate(movement);
        
        corgiSpriteRenderer.transform.position = SpriteTools.ConstrainToScreen(corgiSpriteRenderer);
    }

    private Vector2 ApplyDrunkenness(Vector2 direction)
    {
        if (!isDrunk)
        {
            return direction;
        }

        direction.x = direction.x * -1;
        direction.y = direction.y * -1;
        
        return direction;
    }
    
    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Moonshine")
        {
            Destroy(other.gameObject);
            Sounds.PlayMoonshineSound();
            GetPlastered();
        }
    }
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Beer")
        {
            GetDrunk();
            Sounds.PlayBeerSound();
            Destroy(other.gameObject);
        }
        
        if (other.gameObject.tag == "Pill")
        {
            SoberUp();
            Sounds.PlayPillSound();
            Destroy(other.gameObject);
        }

        if (other.gameObject.tag == "Bone")
        {
            Destroy(other.gameObject);
            ScoreKeeper.AddPoint();
            Sounds.PlayBoneSound();
            UI.SetScoreText(ScoreKeeper.GetScore());
        }

        if (other.gameObject.tag == "Moonshine")
        {
            GetPlastered();
            Destroy(other.gameObject);
        }
    }

    private void Inebriate()
    {
        ChangeToDrunkSprite();
        StartSoberingUp();
        BubbleParticles.Play();
    }
    
    private void GetPlastered()
    {
        isPlastered = true;
        Inebriate();
    }
    
    private void GetDrunk()
    {
        isDrunk = true;
        Inebriate();
    }

    private void StartSoberingUp()
    {
        if (soberUpCoroutine != null)
        {
            StopCoroutine(soberUpCoroutine);
        }
        
        soberUpCoroutine = StartCoroutine(CountdownUntilSober());
    }

    IEnumerator CountdownUntilSober()
    {
        yield return new WaitForSeconds(GameParameters.CorgiDrunkSeconds);
        SoberUp();
    }

    private void SoberUp()
    {
        isDrunk = false;
        isPlastered = false;
        ChangeToNormalSprite();
        BubbleParticles.Stop();
    }

    private void ChangeToNormalSprite()
    {
        corgiSpriteRenderer.sprite = NormalSprite;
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
