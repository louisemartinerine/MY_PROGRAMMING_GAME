using System;
using System.Threading.Tasks;
using Godot;
using MindQuest.Core;

namespace MindQuest.Account
{
    /// <summary>
    /// Manages user authentication, registration, guest modes, and cloud session states.
    /// </summary>
    public class AccountManager
    {
        private readonly FirebaseService _firebase;
        private readonly SaveSystem _saveSystem;

        public event Action<string>? OnStatusMessage;
        public event Action<bool>? OnAuthCompleted;

        public AccountManager(FirebaseService firebase, SaveSystem saveSystem)
        {
            _firebase = firebase;
            _saveSystem = saveSystem;
        }

        public async Task<bool> RegisterAsync(string username, string email, string password)
        {
            OnStatusMessage?.Invoke("Connecting to Mind Quest Cloud...");
            var result = await _firebase.SignUpWithEmailAsync(email, password);

            if (result.Success)
            {
                _saveSystem.CurrentData.AccountId = result.UserId;
                _saveSystem.CurrentData.Username = username;
                _saveSystem.CurrentData.Email = email;
                await _saveSystem.SaveGameAsync(_firebase);

                OnStatusMessage?.Invoke(result.Message);
                OnAuthCompleted?.Invoke(true);
                return true;
            }
            else
            {
                OnStatusMessage?.Invoke($"Registration failed: {result.Message}");
                OnAuthCompleted?.Invoke(false);
                return false;
            }
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            OnStatusMessage?.Invoke("Authenticating credentials...");
            var result = await _firebase.SignInWithEmailAsync(email, password);

            if (result.Success)
            {
                _saveSystem.CurrentData.AccountId = result.UserId;
                _saveSystem.CurrentData.Email = email;
                await _saveSystem.LoadGameAsync(_firebase);

                OnStatusMessage?.Invoke($"Welcome back, {_saveSystem.CurrentData.Username}!");
                OnAuthCompleted?.Invoke(true);
                return true;
            }
            else
            {
                OnStatusMessage?.Invoke($"Login failed: {result.Message}");
                OnAuthCompleted?.Invoke(false);
                return false;
            }
        }

        public async Task<bool> LoginWithGoogleShortcutAsync(string googleIdToken)
        {
            OnStatusMessage?.Invoke("Signing in with Google...");
            var result = await _firebase.SignInWithGoogleTokenAsync(googleIdToken);

            if (result.Success)
            {
                _saveSystem.CurrentData.AccountId = result.UserId;
                await _saveSystem.LoadGameAsync(_firebase);
                OnStatusMessage?.Invoke("Google login successful!");
                OnAuthCompleted?.Invoke(true);
                return true;
            }
            else
            {
                OnStatusMessage?.Invoke($"Google login failed: {result.Message}");
                OnAuthCompleted?.Invoke(false);
                return false;
            }
        }

        public async Task<bool> ResetPasswordAsync(string email)
        {
            OnStatusMessage?.Invoke("Sending password recovery email...");
            bool sent = await _firebase.SendPasswordResetEmailAsync(email);
            if (sent)
            {
                OnStatusMessage?.Invoke("Password recovery link sent! Check your inbox.");
            }
            else
            {
                OnStatusMessage?.Invoke("Could not send recovery email. Verify the address.");
            }
            return sent;
        }

        public void PlayAsGuest()
        {
            _saveSystem.CurrentData.AccountId = "GUEST_" + SaveSystem.GenerateDeviceFingerprint();
            _saveSystem.CurrentData.Username = "Guest Debugger";
            OnStatusMessage?.Invoke("Playing in Offline / Guest Mode.");
            OnAuthCompleted?.Invoke(true);
        }
    }
}
