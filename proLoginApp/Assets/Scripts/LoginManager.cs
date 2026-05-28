using UnityEngine;
using TMPro; 

public class LoginManager : MonoBehaviour
{
    
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;

    
    public void LoginButtonPressed()
    {
        
        string username = usernameInput.text;
        string password = passwordInput.text;

       
        if (username == "admin" && password == "1234")
        {
            
            Debug.Log("Login Successful! GREAT WORK!");
        }
        else
        {
            
            Debug.Log("Login Failed! TRY AGAIN.");
        }
    }
}