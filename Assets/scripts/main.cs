using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class main : MonoBehaviour
{
    //add controls(variables)

    public static bool watching_ad= false;
    public bool watched_rewared =false;
    //game and menu controls(variables)
    public Transform Player, Walls_parent;

    public GameObject[] wall_pref;

    public static bool _state, _isStarted, _isPaused;

    public static int score;

    public int[] _highscores;

    public int games_ended =0, guide_watched = 0;

    public float speed = 1;

    public TMP_Text[] _highscores_text, scores_txt;

    //popups controls(variables;)

    public GameObject Reveive_popup, GameOver_popup, Guide_popup;

    public Slider reviveTime_sl;

    public void DeclineRevive(){
        reviveTime_sl.value =0;
        watching_ad = false;
    }

    public void AcceptRevive(){
        games_ended =0;
        watching_ad = true;

        AdsManager.Instance.ShowRewardedInterstitial();
        AdsManager.Instance.OnRewardedInterstitialEarned += reward => {
            Debug.Log($"Гравець отримав {reward.Amount} {reward.Type}");
            watching_ad = false;
            _isPaused = false;
            Reveive_popup.SetActive(false);
            watched_rewared = true;
        };
    }
    private void Start() {
          for (int i = 0; i < 3; i++)
            {
                _highscores[i] = PlayerPrefs.GetInt("H"+i);
                _highscores_text[i].text = _highscores[i]+"";
            }
            guide_watched = PlayerPrefs.GetInt("Guide");
            Guide_popup.SetActive(guide_watched ==1? false:true);
            guide_watched = 1;
            PlayerPrefs.SetInt("Guide", guide_watched);
    }

    public void StartGame() {
        watched_rewared =false;
        _isStarted = true;
        _isPaused = false;
        
        score = 0;

        reviveTime_sl.value =5;

        Reveive_popup.SetActive(false);
        GameOver_popup.SetActive(false);

        foreach (Transform item in Walls_parent)
        {
            Destroy(item.gameObject);
        }

        StartCoroutine(Wall_Movement());
    }

    public IEnumerator ChangeSize()
    {
        if(_isStarted && !_isPaused){
            if (_state)
            {
                _state = !_state;
                for (int i = 0; i < 3; i++)
                {
                    Player.localScale -= new Vector3(1,1,0);
                    Player.position -= new Vector3(0,0.1f,0);
                    yield return new WaitForSeconds(0.02f);
                }
            }
            else
            {
                _state = !_state;
                for (int i = 0; i < 3; i++)
                {
                    Player.localScale += new Vector3(1,1,0);
                    Player.position += new Vector3(0,0.1f,0);
                    yield return new WaitForSeconds(0.02f);
                }
            }  
        }
    }

    

    public IEnumerator Wall_Movement()
    {
        int step = 60;

        while (_isStarted)
        {
            if(!_isPaused){
                yield return new WaitForSeconds(0.1f/speed);

                if(step>=60){
                    int pos =Random.Range(0, wall_pref.Length);

                    Instantiate(wall_pref[pos], new Vector3(4,pos>0?0:-1.25f,0),Quaternion.identity, Walls_parent);

                    step=0;
                }

                step++;

                foreach (Transform item in Walls_parent)
                {
                    item.GetComponent<Rigidbody2D>().linearVelocity = new Vector3(-speed,0,0);
                }
            }else{
                if(watched_rewared){
                    watched_rewared = false;
                    _isPaused = false;
                    _isStarted = false;
                }
                if(Reveive_popup.activeSelf == false && _isPaused){
                    Reveive_popup.SetActive(true);
                }
                foreach (Transform item in Walls_parent)
                {
                    item.GetComponent<Rigidbody2D>().linearVelocity = new Vector3(0,0,0);
                }

                yield return new WaitForSeconds(0.1f);

                if(reviveTime_sl.value >0 ){
                    if(!watching_ad) reviveTime_sl.value -=0.1f;
                }else{
                    _isStarted = false;
                }
            }
        }
        Reveive_popup.SetActive(false);
        GameOver_popup.SetActive(true);

        if(score > _highscores[0]){
            _highscores[2] = _highscores[1];
            _highscores[1] = _highscores[0];
            _highscores[0] = score;

            for (int i = 0; i < 3; i++)
            {
                _highscores_text[i].text = _highscores[i]+"";
                PlayerPrefs.SetInt("H"+i, _highscores[i]);
            }
        }

        games_ended++;

        if(games_ended>=2){
            AdsManager.Instance.ShowInterstitial();
            games_ended =0;
        }
    }

    private void Update() {
        if (Input.GetMouseButtonUp(0))
        {
            StartCoroutine(ChangeSize());
        }
        if(_isStarted){
            foreach (var item in scores_txt)
            {
                item.text = score+"";
            }
            speed = (1+(score/100));
        }
    }
    public void QUIT(){
         #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
