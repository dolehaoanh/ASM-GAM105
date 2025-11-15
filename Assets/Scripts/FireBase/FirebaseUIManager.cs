using TMPro;
using UnityEngine;

public class FirebaseUIManager : MonoBehaviour
{
    public TMP_InputField dk_email;
    public TMP_InputField dk_pass;
    public TMP_InputField dn_email;
    public TMP_InputField dn_pass;
    public TMP_InputField rs_email;

    public void Button_DangKy()
    {
        FirebaseManager.fb.DangKyTK(dk_email.text, dk_pass.text);
    }

    public void Button_DangNhap()
    {
        FirebaseManager.fb.DangNhapTK(dn_email.text, dn_pass.text);
    }

    public void Button_Email()
    {
        // FirebaseManager.fb.SendResetPasswordEmail(rs_email.text);
        FirebaseManager.fb.SendResetPasswordEmail(rs_email.text);
    }

    public void Button_Read()
    {
        FirebaseManager.fb.KiemTra();
    }

    public void Button_Update()
    {

    }

    public void Button_SignOut()
    {
        FirebaseManager.fb.SignOut();
    }
}
