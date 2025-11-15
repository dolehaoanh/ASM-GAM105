using Firebase.Extensions;
using Firebase;
using UnityEngine;
using Firebase.Auth;
using Firebase.Database;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager fb;
    FirebaseApp app;
    FirebaseAuth auth;
    DatabaseReference db;

    public FirebaseUser user;

    private void Awake()
    {
        fb = this;
    }
    void Start()
    {
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == Firebase.DependencyStatus.Available)
            {
                // Create and hold a reference to your FirebaseApp,
                // where app is a Firebase.FirebaseApp property of your application class.
                app = Firebase.FirebaseApp.DefaultInstance;
                auth = FirebaseAuth.DefaultInstance;
                db = FirebaseDatabase.DefaultInstance.RootReference;

                // Set a flag here to indicate whether Firebase is ready to use by your app.
            }
            else
            {
                UnityEngine.Debug.LogError(System.String.Format(
                  "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
                // Firebase Unity SDK is not safe to use here.
            }
        });
    }
    public void DangKyTK(string email, string password)
    {
        auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWith(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("CreateUserWithEmailAndPasswordAsync was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("CreateUserWithEmailAndPasswordAsync encountered an error: " + task.Exception);
                return;
            }

            // Firebase user has been created.
            Firebase.Auth.AuthResult result = task.Result;
            Debug.LogFormat("Firebase user created successfully: {0} ({1})",
                result.User.DisplayName, result.User.UserId);
        });
    }

    public void DangNhapTK(string email, string password)
    {
        auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWith(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("SignInWithEmailAndPasswordAsync was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("SignInWithEmailAndPasswordAsync encountered an error: " + task.Exception);
                return;
            }

            user = auth.CurrentUser;
            Firebase.Auth.AuthResult result = task.Result;
            Debug.LogFormat("User signed in successfully: {0} ({1})",
                result.User.DisplayName, result.User.UserId);
        });
    }

    public void SignOut()
    {
        auth.SignOut(); // Hoac su dung FirebaseAuth.DefaultInstance.SignOut();
        user = auth.CurrentUser; // hoac user = null;
        Debug.Log("Dang xuat thanh cong.");
    }

    public void KiemTra()
    {
        user = auth.CurrentUser;
        if (user == null)
        {
            Debug.Log("Khong co tai khoan nao dang duoc dang nhap.");
        }
        else
        {
            Debug.Log($"Ban dang dang nhap: {user.Email}");
        }
    }

    public void SendResetPasswordEmail(string emailAddress)
    {
        auth.SendPasswordResetEmailAsync(emailAddress).ContinueWith(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("SendPasswordResetEmailAsync was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("SendPasswordResetEmailAsync encountered an error: " + task.Exception);
                return;
            }

            Debug.Log("Password reset email sent successfully.");
        });
    }

    public void GhiDuLieu(FirebaseUser user, int lv, int sc)
    {
        Leaderboard lb = new Leaderboard()
        {
            levelId = lv,
            score = sc
        };
        var data = JsonUtility.ToJson(lb); // Chuyển dữ liệu thành dạng json
        db.Child("Leaderboard").Child(user.UserId).SetRawJsonValueAsync(data);
        
    }
}
