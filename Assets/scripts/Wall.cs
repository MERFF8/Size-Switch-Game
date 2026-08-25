using UnityEngine;

public class Wall : MonoBehaviour
{
    public int _type; //0 -passable; 1 -breakable; 2-mixed;
    public int _parts; // how much parts will spawn on destroy; base = 9

    public GameObject sfxr_pref;

    private bool score_added =false;

    public GameObject part_pref;
    private void OnCollisionEnter2D(Collision2D other) {
        if(other.transform.tag == "Player")
        {
            if (main._state)
            {
                if(_type == 1 || _type == 2)
                {
                    for (int i = 0; i < _parts; i++)
                    {
                        GameObject g = Instantiate(part_pref, new Vector3(this.transform.position.x, i,0), Quaternion.identity);
                        g.GetComponent<Rigidbody2D>().linearVelocity = new Vector3(Random.Range(-2,2),0,0);
                        Destroy(g,8f);
                    }

                    GameObject sfrx =Instantiate(sfxr_pref);
                    Destroy(sfrx, 0.2f);

                    main.score++;
                    
                    Destroy(this.gameObject);
                }
                else
                {
                    main._isPaused = true;
                }
            }
            else
            {
                main._isPaused = true;
            }
        }
        Destroy(this.gameObject);
    }
    private void Update() {
        if (transform.position.x <-3)
        {
            Destroy(this.gameObject);
        }
        if(transform.position.x <-1 && score_added==false){
            main.score ++;
            score_added=true;
        }
    }
}
