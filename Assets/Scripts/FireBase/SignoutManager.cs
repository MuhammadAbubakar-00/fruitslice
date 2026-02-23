using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SignoutManager : MonoBehaviour
{
    
    public void SignOutUser()
    {
        FirebaseAuthManager.Instance.auth.SignOut();
    }
}
