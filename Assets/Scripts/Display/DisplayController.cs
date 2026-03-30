using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Display
{
    public class DisplayController : MonoBehaviour
    {
        public static DisplayController Instance;

        private List<Resolution> m_resolutionList = new();
        private readonly List<string> m_framerateList = new();

        private readonly List<int> m_fpsList = new(new[]
        {
            -1, 
            240,
            144,
            120,
            60
        });

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitFrameList();
            FillUpResolutionList();
        }

        private void FillUpResolutionList()
        {
            var resolutions = Screen.resolutions;

            m_resolutionList = resolutions
                .GroupBy(r => (r.width, r.height)) 
                .Select(g => g.OrderByDescending(r 
                    => r.refreshRateRatio.value).First())
                .OrderByDescending(r => r.width * r.height)
                .ToList();
        }

        public void SetResolution(int resolutionIndex)
        {
            Debug.Log(resolutionIndex);
            var resolution = m_resolutionList[resolutionIndex];

            var mode = PlayerPrefs.GetInt("FullScreen", 1) == 1
                ? FullScreenMode.FullScreenWindow
                : FullScreenMode.Windowed;

            Screen.SetResolution(resolution.width, resolution.height, mode);
            
            Debug.Log($"Current: {Screen.width} x {Screen.height}");

            PlayerPrefs.SetInt("Resolution", resolutionIndex);
        }

        public void ToggleFullScreen(bool isFullScreen)
        {
            var currentIndex = PlayerPrefs.GetInt("Resolution", 0);
            var res = m_resolutionList[currentIndex];

            var mode = isFullScreen
                ? FullScreenMode.FullScreenWindow 
                : FullScreenMode.Windowed;

            Screen.SetResolution(res.width, res.height, mode);

            PlayerPrefs.SetInt("FullScreen", isFullScreen ? 1 : 0);
        }

        public void ToggleVSync(bool isVSync)
        {
            QualitySettings.vSyncCount = isVSync ? 1 : 0;

            if (isVSync)
            {
                Application.targetFrameRate = -1;
            }

            PlayerPrefs.SetInt("VSync", isVSync ? 1 : 0);
        }

        public void SetFramerate(int framerateIndex)
        {
            var framerate = m_fpsList[framerateIndex];

            QualitySettings.vSyncCount = 0;

            Application.targetFrameRate = framerate;

            PlayerPrefs.SetInt("Framerate", framerateIndex);
        }

        public List<string> GetResolutionList()
        {
            List<string> resolutions = new();

            foreach (var resolution in m_resolutionList)
            {
                var hz = Mathf.RoundToInt((float)resolution.refreshRateRatio.value);

                resolutions.Add($"{resolution.width} x {resolution.height} ({hz}Hz)");
            }

            return resolutions;
        }

        private void InitFrameList()
        {
            foreach (var fps in m_fpsList)
            {
                m_framerateList.Add(fps == -1 ? "Unlimited" : fps.ToString());
            }
        }

        public List<string> GetFramerateList()
        {
            return m_framerateList;
        }
    }
}