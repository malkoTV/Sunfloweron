using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;
#if UNITY_EDITOR
using ParrelSync;
#endif

public static class Authentication
{
    public static LocalPlayer CurrentPlayer;
    
    public static string PlayerId => AuthenticationService.Instance.PlayerId;
    public static bool IsSignedIn => AuthenticationState == AuthState.Authenticated;
    public static AuthState AuthenticationState { get; private set; } = AuthState.Initialized;
    
    public enum AuthState
    {
        Initialized,
        Authenticating,
        Authenticated,
        Error,
        TimedOut
    }
    
    public static async Task<AuthState> Authenticate(string profile, int tries = 5)
    {
        //If we are already authenticated, just return Auth
        if (AuthenticationState == AuthState.Authenticated)
        {
            return AuthenticationState;
        }

        if (AuthenticationState == AuthState.Authenticating)
        {
            Debug.LogWarning("Cant Authenticate if we are authenticating or authenticated");
            await Authenticating();
            return AuthenticationState;
        }

        var profileOptions = new InitializationOptions();

#if UNITY_EDITOR
        // Remove this if you don't have ParrelSync installed. 
        // It's used to differentiate the clients, otherwise Lobby will count them as the same
        if (ClonesManager.IsClone()) profileOptions.SetProfile(ClonesManager.GetArgument());
        else profileOptions.SetProfile("Primary");
#endif
        
        profileOptions.SetProfile(profile);
        await UnityServices.InitializeAsync(profileOptions);
        await SignInAnonymouslyAsync(tries);

        return AuthenticationState;
    }

    public static void SignOut()
    {
        AuthenticationService.Instance.SignOut(false);
        AuthenticationState = AuthState.Initialized;
    }

    //Awaitable task that will pass once authentication is done.
    private static async Task<AuthState> Authenticating()
    {
        while (AuthenticationState == AuthState.Authenticating || AuthenticationState == AuthState.Initialized)
        {
            await Task.Delay(200);
        }

        return AuthenticationState;
    }

    private static bool DoneAuthenticating()
    {
        return AuthenticationState != AuthState.Authenticating &&
               AuthenticationState != AuthState.Initialized;
    }

    private static async Task SignInAnonymouslyAsync(int maxRetries)
    {
        AuthenticationState = AuthState.Authenticating;
        var tries = 0;
        while (AuthenticationState == AuthState.Authenticating && tries < maxRetries)
        {
            try
            {

                //To ensure staging login vs non staging
                await AuthenticationService.Instance.SignInAnonymouslyAsync();

                if (AuthenticationService.Instance.IsSignedIn && AuthenticationService.Instance.IsAuthorized)
                {
                    AuthenticationState = AuthState.Authenticated;
                    break;
                }
            }
            catch (AuthenticationException ex)
            {
                // Compare error code to AuthenticationErrorCodes
                // Notify the player with the proper error message
                Debug.LogError(ex);
                AuthenticationState = AuthState.Error;
            }
            catch (RequestFailedException exception)
            {
                // Compare error code to CommonErrorCodes
                // Notify the player with the proper error message
                Debug.LogError(exception);
                AuthenticationState = AuthState.Error;
            }

            tries++;
            await Task.Delay(1000);
        }

        if (AuthenticationState != AuthState.Authenticated)
        {
            Debug.LogWarning($"Player was not signed in successfully after {tries} attempts");
            AuthenticationState = AuthState.TimedOut;
        }
    }
}