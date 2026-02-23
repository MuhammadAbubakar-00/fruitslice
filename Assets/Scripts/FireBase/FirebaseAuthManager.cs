
using UnityEngine;
using Firebase.Auth;
using Firebase;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;


public class FirebaseAuthManager : MonoBehaviour
{
    public static FirebaseAuthManager Instance { get; private set; }
    // Firebase Variables
    [Header("Firebase Auth Settings")]
    public DependencyStatus dependencyStatus;
    public FirebaseAuth auth;
    public FirebaseUser user;

    // login Variables
    [Header("User Info")]
    public InputField emailInput;
    public InputField passwordInput;

    // Register Variables
    [Header("Register Info")]
    public InputField NameInput;
    public InputField EmailInput;
    public InputField PasswordInput;
    public InputField ConfirmPasswordInput;

    void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(Instance.gameObject);
            Instance = this;
        }
        else  
        {
            Instance = this;

        }
        DontDestroyOnLoad(this.gameObject);
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {});

    }
    void Start() 
    {
     InitializeFirebase();
    }

    void InitializeFirebase() 
    {
     auth = FirebaseAuth.DefaultInstance;
     auth.StateChanged += AuthStateChanged;
     AuthStateChanged(this, null);
    }

void AuthStateChanged(object sender, System.EventArgs eventArgs) 
{
  if (auth.CurrentUser != user) {
    bool signedIn = user != auth.CurrentUser && auth.CurrentUser != null
        && auth.CurrentUser.IsValid();
    if (!signedIn && user != null) {
      Debug.Log("Signed out " + user.UserId);
      SceneManager.LoadScene(0); // Load login scene on sign out
      clearAllFields();
    }
    user = auth.CurrentUser;
    if (signedIn) {
      Debug.Log("Signed in " + user.UserId);
      SceneManager.LoadScene(1); // Load main menu scene on sign in
      //Emailverification();

    }
  }
}

void OnDestroy() {
  auth.StateChanged -= AuthStateChanged;
  auth = null;
}
public void SignOutUser()
{
  if(auth != null && user != null)
    {
        auth.SignOut();
    }
}

void clearAllFields()
{
    NameInput.text = "";
    EmailInput.text = "";
    PasswordInput.text = "";
    ConfirmPasswordInput.text = "";
} 
 

public void Signup()
    {
        if (NameInput.text == "" || EmailInput.text == "" || PasswordInput.text == "" || ConfirmPasswordInput.text == "")
        {
            Debug.Log("Please fill in all fields");
            return;
        }  
        else if (PasswordInput.text != ConfirmPasswordInput.text)
        {
            Debug.Log("Passwords do not match");
            return;
        }
        else
        {
        auth = FirebaseAuth.DefaultInstance;
        auth.CreateUserWithEmailAndPasswordAsync(EmailInput.text, PasswordInput.text).ContinueWith(task => {
        if (task.IsCanceled) {
        Debug.LogError("CreateUserWithEmailAndPasswordAsync was canceled.");
        return;
        }
        if (task.IsFaulted)
        {
            Debug.LogError("CreateUserWithEmailAndPasswordAsync encountered an error: " + task.Exception);
            return;
        }

  // Firebase user has been created.
      AuthResult result = task.Result;
      Debug.LogFormat("Firebase user created successfully: {0} ({1})",
      result.User.DisplayName, result.User.UserId);
});
            
        } 
      
    }

    public void UserExists()
    {
        auth = FirebaseAuth.DefaultInstance;
auth.SignInWithEmailAndPasswordAsync(emailInput.text, passwordInput.text).ContinueWith(task => {
  if (task.IsCanceled) {
    Debug.LogError("SignInWithEmailAndPasswordAsync was canceled.");
    return;
  }
  if (task.IsFaulted) {
    Debug.LogError("SignInWithEmailAndPasswordAsync encountered an error: " + task.Exception);
    return;
  }

  AuthResult result = task.Result;
  Debug.LogFormat("User signed in successfully: {0} ({1})",
  
    result.User.DisplayName, result.User.UserId);
   
   
});
    }

    public void Emailverification()
  {
    Firebase.Auth.FirebaseUser user = auth.CurrentUser;
if (user != null) {
  user.SendEmailVerificationAsync().ContinueWith(task => {
    if (task.IsCanceled) {
      Debug.LogError("SendEmailVerificationAsync was canceled.");
      return;
    }
    if (task.IsFaulted) {
      Debug.LogError("SendEmailVerificationAsync encountered an error: " + task.Exception);
      return;
    }

    Debug.Log("Email sent successfully.");
  });
}
  }
}