using UnityEngine;

public class PianoControllerLab1 : MonoBehaviour
{
    AudioSource _do, _re, _mi, _fa, _sol, _la, _ti, _do2, _ru, _mu, _su, _lu, _tu;
    SpriteRenderer sr_do, sr_re, sr_mi, sr_fa, sr_sol, sr_la, sr_ti, sr_do2, sr_ru, sr_mu, sr_su, sr_lu, sr_tu;
    Color defaultColor = Color.white;
    // Dung mau yellow that 'punchy va vivid' ^__^
    Color pressedColor = new Color(1f, 0.85f, 0.4f); // RGB: 255, 217, 0

    public Sprite blackKey, blackBlues;

    void Start()
    {
        Debug.Log(message: "Start Piano Minigame!");
        //AudioSource gets
        _do = GameObject.FindWithTag("do").GetComponent<AudioSource>();
        _re = GameObject.FindWithTag("re").GetComponent<AudioSource>();
        _mi = GameObject.FindWithTag("mi").GetComponent<AudioSource>();
        _fa = GameObject.FindWithTag("fa").GetComponent<AudioSource>();
        _sol = GameObject.FindWithTag("sol").GetComponent<AudioSource>();
        _la = GameObject.FindWithTag("la").GetComponent<AudioSource>();
        _ti = GameObject.FindWithTag("ti").GetComponent<AudioSource>();
        _do2 = GameObject.FindWithTag("do2").GetComponent<AudioSource>();

        //Sharps & Flats AudioSource gets
        _ru = GameObject.FindWithTag("ru").GetComponent<AudioSource>();
        _mu = GameObject.FindWithTag("mu").GetComponent<AudioSource>();
        _su = GameObject.FindWithTag("su").GetComponent<AudioSource>();
        _lu = GameObject.FindWithTag("lu").GetComponent<AudioSource>();
        _tu = GameObject.FindWithTag("tu").GetComponent<AudioSource>();

        //SpriteRenderer gets
        sr_do = GameObject.FindWithTag("do").GetComponent<SpriteRenderer>();
        sr_re = GameObject.FindWithTag("re").GetComponent<SpriteRenderer>();
        sr_mi = GameObject.FindWithTag("mi").GetComponent<SpriteRenderer>();
        sr_fa = GameObject.FindWithTag("fa").GetComponent<SpriteRenderer>();
        sr_sol = GameObject.FindWithTag("sol").GetComponent<SpriteRenderer>();
        sr_la = GameObject.FindWithTag("la").GetComponent<SpriteRenderer>();
        sr_ti = GameObject.FindWithTag("ti").GetComponent<SpriteRenderer>();
        sr_do2 = GameObject.FindWithTag("do2").GetComponent<SpriteRenderer>();

        //Sharps and Flats SpriteRenderer gets
        sr_ru = GameObject.FindWithTag("ru").GetComponent<SpriteRenderer>();
        sr_mu = GameObject.FindWithTag("mu").GetComponent<SpriteRenderer>();
        sr_su = GameObject.FindWithTag("su").GetComponent<SpriteRenderer>();
        sr_lu = GameObject.FindWithTag("lu").GetComponent<SpriteRenderer>();
        sr_tu = GameObject.FindWithTag("tu").GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A)) { _do.Play(); sr_do.color = pressedColor; }
        if (Input.GetKeyUp(KeyCode.A)) { sr_do.color = defaultColor; }

        if (Input.GetKeyDown(KeyCode.S)) { _re.Play(); sr_re.color = pressedColor; }
        if (Input.GetKeyUp(KeyCode.S)) { sr_re.color = defaultColor; }

        if (Input.GetKeyDown(KeyCode.D)) { _mi.Play(); sr_mi.color = pressedColor; }
        if (Input.GetKeyUp(KeyCode.D)) { sr_mi.color = defaultColor; }

        if (Input.GetKeyDown(KeyCode.F)) { _fa.Play(); sr_fa.color = pressedColor; }
        if (Input.GetKeyUp(KeyCode.F)) { sr_fa.color = defaultColor; }

        if (Input.GetKeyDown(KeyCode.G)) { _sol.Play(); sr_sol.color = pressedColor; }
        if (Input.GetKeyUp(KeyCode.G)) { sr_sol.color = defaultColor; }

        if (Input.GetKeyDown(KeyCode.H)) { _la.Play(); sr_la.color = pressedColor; }
        if (Input.GetKeyUp(KeyCode.H)) { sr_la.color = defaultColor; }

        if (Input.GetKeyDown(KeyCode.J)) { _ti.Play(); sr_ti.color = pressedColor; }
        if (Input.GetKeyUp(KeyCode.J)) { sr_ti.color = defaultColor; }

        if (Input.GetKeyDown(KeyCode.K)) { _do2.Play(); sr_do2.color = pressedColor; }
        if (Input.GetKeyUp(KeyCode.K)) { sr_do2.color = defaultColor; }

        //Sharp and Flats
    if (Input.GetKeyDown(KeyCode.W)) { _ru.Play(); sr_ru.sprite = blackBlues; }
    if (Input.GetKeyUp(KeyCode.W)) { sr_ru.sprite = blackKey; }

    if (Input.GetKeyDown(KeyCode.E)) { _mu.Play(); sr_mu.sprite = blackBlues; }
    if (Input.GetKeyUp(KeyCode.E)) { sr_mu.sprite = blackKey; }

    if (Input.GetKeyDown(KeyCode.T)) { _su.Play(); sr_su.sprite = blackBlues; }
    if (Input.GetKeyUp(KeyCode.T)) { sr_su.sprite = blackKey; }

    if (Input.GetKeyDown(KeyCode.Y)) { _lu.Play(); sr_lu.sprite = blackBlues; }
    if (Input.GetKeyUp(KeyCode.Y)) { sr_lu.sprite = blackKey; }

    if (Input.GetKeyDown(KeyCode.U)) { _tu.Play(); sr_tu.sprite = blackBlues; }
    if (Input.GetKeyUp(KeyCode.U)) { sr_tu.sprite = blackKey; }
    }
}
