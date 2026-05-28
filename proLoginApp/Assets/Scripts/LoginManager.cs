using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class LoginManager : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;

    public void LoginButtonPressed()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        if ((username == "admin" || username == "ADMIN") && password == "1234")
        {
            Debug.Log("Login Successful! GREAT WORK!");

            
            SceneManager.LoadScene("GameScene");
        }
        else
        {
            Debug.Log("Login Failed! TRY AGAIN.");
        }
    }
}