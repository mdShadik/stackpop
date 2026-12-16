using UnityEngine;

namespace StackPop
{
    /// <summary>
    /// Procedural crisp arcade SFX synthesizer — zero external audio dependencies,
    /// with musical pentatonic combo-pitch escalation!
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private AudioSource _sfxSource;
        private AudioSource _musicSource;
        private AudioSource _comboMusicSource;
        private AudioClip _musicLoopClip;
        private AudioClip _comboLayerClip;
        private AudioClip _popClip;
        private AudioClip _collapseClip;
        private AudioClip _penaltyClip;
        private AudioClip _shootClip;
        private AudioClip _buttonClip;
        private AudioClip _unlockClip;
        private AudioClip _armorCrackClip;
        private AudioClip _chillClip;
        private AudioClip _empClip;
        private AudioClip _feverClip;
        private AudioClip _bossClip;
        private AudioClip _bombClip;
        private AudioClip _missionClip;

        private bool _isPlayingGameplay;
        private float _comboLayerMix;
        private float _musicPitch = 1f;

        // Pentatonic semitone offsets for joyful ascending combo pops
        private static readonly float[] PentatonicSemitones = { 0, 2, 4, 7, 9, 12, 14, 16, 19, 21, 24 };

        private void Awake()
        {
            _sfxSource = GetComponent<AudioSource>();
            if (_sfxSource == null)
                _sfxSource = gameObject.AddComponent<AudioSource>();

            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.playOnAwake = false;
            _musicSource.loop = true;
            _musicSource.spatialBlend = 0f;
            _musicSource.volume = 0.22f;
            _musicLoopClip = CreateAmbientArcadeMusicClip();
            _musicSource.clip = _musicLoopClip;

            _comboMusicSource = gameObject.AddComponent<AudioSource>();
            _comboMusicSource.playOnAwake = false;
            _comboMusicSource.loop = true;
            _comboMusicSource.spatialBlend = 0f;
            _comboMusicSource.volume = 0f;
            _comboLayerClip = CreateComboArpeggioLayerClip();
            _comboMusicSource.clip = _comboLayerClip;

            _popClip = CreatePopClip();
            _collapseClip = CreateCollapseClip();
            _penaltyClip = CreatePenaltyClip();
            _shootClip = CreateShootClip();
            _buttonClip = CreateButtonClip();
            _unlockClip = CreateUnlockClip();
            _armorCrackClip = CreateArmorCrackClip();
            _chillClip = CreateChillClip();
            _empClip = CreateEmpClip();
            _feverClip = CreateFeverClip();
            _bossClip = CreateBossClip();
            _bombClip = CreateBombClip();
            _missionClip = CreateMissionClip();
            RefreshMusicState();
        }

        private void Update()
        {
            if (_musicSource == null || !SaveManager.MusicEnabled) return;

            float dt = Time.unscaledDeltaTime;
            bool isChill = GameManager.Instance != null && GameManager.Instance.IsChillActive;
            bool highCombo = _isPlayingGameplay && GameManager.Instance != null &&
                             GameManager.Instance.ScoreSystem != null && GameManager.Instance.ScoreSystem.Combo >= 5;

            // Dreamy slow-mo pitch dip during Chill Slow-Mo
            float targetPitch = isChill ? 0.85f : 1.0f;
            _musicPitch = Mathf.Lerp(_musicPitch, targetPitch, 1f - Mathf.Exp(-5f * dt));
            _musicSource.pitch = _musicPitch;

            // Adaptive energetic synth arpeggio layer fades in cleanly at x5+ combo!
            if (_comboMusicSource != null)
            {
                _comboMusicSource.pitch = _musicPitch;
                float targetMix = highCombo ? 0.20f : 0f;
                _comboLayerMix = Mathf.Lerp(_comboLayerMix, targetMix, 1f - Mathf.Exp(-4f * dt));
                _comboMusicSource.volume = _comboLayerMix;
            }
        }

        public void RefreshMusicState()
        {
            if (_musicSource == null) return;
            if (SaveManager.MusicEnabled)
            {
                if (!_musicSource.isPlaying) _musicSource.Play();
                if (_comboMusicSource != null && !_comboMusicSource.isPlaying)
                {
                    _comboMusicSource.timeSamples = _musicSource.timeSamples;
                    _comboMusicSource.Play();
                }
            }
            else
            {
                if (_musicSource.isPlaying) _musicSource.Stop();
                if (_comboMusicSource != null && _comboMusicSource.isPlaying) _comboMusicSource.Stop();
            }
        }

        public void SetMusicIntensity(bool playing)
        {
            _isPlayingGameplay = playing;
            if (_musicSource == null) return;
            _musicSource.volume = playing ? 0.22f : 0.11f;
        }

        public void PlayShoot()
        {
            if (!SaveManager.SfxEnabled || _shootClip == null) return;
            _sfxSource.pitch = UnityEngine.Random.Range(0.95f, 1.08f);
            _sfxSource.PlayOneShot(_shootClip, 0.35f);
        }

        public void PlayLayerPop(int combo)
        {
            if (!SaveManager.SfxEnabled || _popClip == null) return;
            int idx = Mathf.Clamp(combo - 1, 0, PentatonicSemitones.Length - 1);
            float semitones = PentatonicSemitones[idx];
            _sfxSource.pitch = Mathf.Pow(2f, semitones / 12f);
            _sfxSource.PlayOneShot(_popClip, 0.72f);
        }

        public void PlayTowerCollapse()
        {
            if (!SaveManager.SfxEnabled || _collapseClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_collapseClip, 0.85f);
        }

        public void PlayWrongColorPenalty()
        {
            if (!SaveManager.SfxEnabled || _penaltyClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_penaltyClip, 0.75f);
        }

        public void PlayButtonClick()
        {
            if (!SaveManager.SfxEnabled || _buttonClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_buttonClip, 0.45f);
        }

        public void PlayGreenUnlocked()
        {
            if (!SaveManager.SfxEnabled || _unlockClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_unlockClip, 0.8f);
        }

        public void PlayArmorCrack()
        {
            if (!SaveManager.SfxEnabled || _armorCrackClip == null) return;
            _sfxSource.pitch = UnityEngine.Random.Range(0.96f, 1.06f);
            _sfxSource.PlayOneShot(_armorCrackClip, 0.78f);
        }

        public void PlayChillTrigger()
        {
            if (!SaveManager.SfxEnabled || _chillClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_chillClip, 0.75f);
        }

        public void PlayEmpBlast()
        {
            if (!SaveManager.SfxEnabled || _empClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_empClip, 0.88f);
        }

        public void PlayFeverBurst()
        {
            if (!SaveManager.SfxEnabled || _feverClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_feverClip, 0.90f);
        }

        public void PlayBossWarning()
        {
            if (!SaveManager.SfxEnabled || _bossClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_bossClip, 0.72f);
        }

        public void PlayBombExplosion()
        {
            if (!SaveManager.SfxEnabled || _bombClip == null) return;
            _sfxSource.pitch = UnityEngine.Random.Range(0.94f, 1.04f);
            _sfxSource.PlayOneShot(_bombClip, 0.88f);
        }

        public void PlayMissionComplete()
        {
            if (!SaveManager.SfxEnabled || _missionClip == null) return;
            _sfxSource.pitch = 1f;
            _sfxSource.PlayOneShot(_missionClip, 0.80f);
        }

        private static AudioClip CreatePopClip()
        {
            const int sr = 44100;
            float dur = 0.13f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 28f);
                // Crisp upward bubble-pop pitch bend + marimba harmonic
                float freq = Mathf.Lerp(380f, 760f, Mathf.Clamp01(t * 22f));
                phase += 2f * Mathf.PI * freq / sr;
                float sig = Mathf.Sin(phase) * 0.75f + Mathf.Sin(phase * 2f) * 0.25f;
                data[i] = sig * env * 0.85f;
            }

            AudioClip clip = AudioClip.Create("SFX_Pop", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateCollapseClip()
        {
            const int sr = 44100;
            float dur = 0.28f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float phaseLow = 0f;
            float phaseHi = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float envLow = Mathf.Exp(-t * 14f);
                float envHi = Mathf.Exp(-t * 10f);
                float fLow = Mathf.Lerp(170f, 58f, Mathf.Clamp01(t * 6f));
                float fHi = t < 0.10f ? 523.25f : 783.99f; // C5 -> G5 sparkle
                phaseLow += 2f * Mathf.PI * fLow / sr;
                phaseHi += 2f * Mathf.PI * fHi / sr;
                data[i] = (Mathf.Sin(phaseLow) * envLow * 0.65f + Mathf.Sin(phaseHi) * envHi * 0.35f);
            }

            AudioClip clip = AudioClip.Create("SFX_Collapse", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreatePenaltyClip()
        {
            const int sr = 44100;
            float dur = 0.24f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 9f);
                float freq = Mathf.Lerp(210f, 118f, t / dur);
                phase += 2f * Mathf.PI * freq / sr;
                // Soft saw-like buzz
                float saw = (Mathf.Sin(phase) + 0.45f * Mathf.Sin(phase * 2f) + 0.25f * Mathf.Sin(phase * 3f)) * 0.55f;
                data[i] = saw * env;
            }

            AudioClip clip = AudioClip.Create("SFX_Penalty", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateShootClip()
        {
            const int sr = 44100;
            float dur = 0.065f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 48f);
                float freq = Mathf.Lerp(920f, 340f, t / dur);
                phase += 2f * Mathf.PI * freq / sr;
                data[i] = Mathf.Sin(phase) * env * 0.7f;
            }

            AudioClip clip = AudioClip.Create("SFX_Shoot", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateButtonClip()
        {
            const int sr = 44100;
            float dur = 0.045f;
            int count = (int)(sr * dur);
            float[] data = new float[count];

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 75f);
                data[i] = Mathf.Sin(2f * Mathf.PI * 660f * t) * env * 0.6f;
            }

            AudioClip clip = AudioClip.Create("SFX_Button", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateUnlockClip()
        {
            const int sr = 44100;
            float dur = 0.45f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                int noteIdx = Mathf.Clamp((int)(t / 0.1f), 0, notes.Length - 1);
                float localT = t - noteIdx * 0.1f;
                float env = Mathf.Exp(-localT * 12f);
                data[i] = Mathf.Sin(2f * Mathf.PI * notes[noteIdx] * t) * env * 0.65f;
            }

            AudioClip clip = AudioClip.Create("SFX_Unlock", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateArmorCrackClip()
        {
            const int sr = 44100;
            float dur = 0.14f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 32f);
                // Metallic inharmonic clank
                float sig = Mathf.Sin(2f * Mathf.PI * 1120f * t) * 0.5f
                          + Mathf.Sin(2f * Mathf.PI * 1790f * t) * 0.35f
                          + Mathf.Sin(2f * Mathf.PI * 2650f * t) * 0.15f;
                data[i] = sig * env * 0.85f;
            }
            AudioClip clip = AudioClip.Create("SFX_ArmorCrack", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateChillClip()
        {
            const int sr = 44100;
            float dur = 0.36f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float[] notes = { 1046.5f, 1318.5f, 1568.0f };
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                int idx = Mathf.Clamp((int)(t / 0.08f), 0, notes.Length - 1);
                float env = Mathf.Exp(-(t - idx * 0.08f) * 11f);
                data[i] = (Mathf.Sin(2f * Mathf.PI * notes[idx] * t) * 0.7f + Mathf.Sin(2f * Mathf.PI * notes[idx] * 2f * t) * 0.25f) * env * 0.7f;
            }
            AudioClip clip = AudioClip.Create("SFX_Chill", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateEmpClip()
        {
            const int sr = 44100;
            float dur = 0.42f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 8.5f);
                float freq = Mathf.Lerp(420f, 52f, Mathf.Clamp01(t * 3.5f));
                phase += 2f * Mathf.PI * freq / sr;
                data[i] = (Mathf.Sin(phase) * 0.8f + Mathf.Sin(phase * 1.5f) * 0.2f) * env;
            }
            AudioClip clip = AudioClip.Create("SFX_Emp", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateFeverClip()
        {
            const int sr = 44100;
            float dur = 0.52f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 5.5f);
                float sweep = Mathf.Lerp(261.6f, 1046.5f, Mathf.Clamp01(t * 2.5f));
                phase += 2f * Mathf.PI * sweep / sr;
                float chord = Mathf.Sin(2f * Mathf.PI * 523.25f * t) * 0.3f
                            + Mathf.Sin(2f * Mathf.PI * 659.25f * t) * 0.3f
                            + Mathf.Sin(2f * Mathf.PI * 783.99f * t) * 0.3f;
                data[i] = (Mathf.Sin(phase) * 0.45f + chord * 0.55f) * env * 0.85f;
            }
            AudioClip clip = AudioClip.Create("SFX_Fever", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateBossClip()
        {
            const int sr = 44100;
            float dur = 0.48f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float freq = t < 0.22f ? 196.0f : 146.8f; // G3 -> D3 bold brassy call
                float localT = t < 0.22f ? t : (t - 0.22f);
                float env = Mathf.Exp(-localT * 6.5f);
                float brass = (Mathf.Sin(2f * Mathf.PI * freq * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * freq * 2f * t) + 0.25f * Mathf.Sin(2f * Mathf.PI * freq * 3f * t)) * 0.55f;
                data[i] = brass * env;
            }
            AudioClip clip = AudioClip.Create("SFX_Boss", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateAmbientArcadeMusicClip()
        {
            // Light, joyful, non-fatiguing 8-beat pentatonic marimba + warm bass arcade loop (116 BPM)
            const int sr = 22050;
            float bpm = 116f;
            float stepDur = 60f / bpm / 2f; // 8th-note steps
            const int totalSteps = 32; // 4 bars seamless loop
            int count = (int)(sr * stepDur * totalSteps);
            float[] data = new float[count];

            // C major pentatonic upbeat pattern (0 = rest)
            float[] melody =
            {
                523.25f, 0f, 659.25f, 523.25f, 783.99f, 0f, 659.25f, 0f,
                587.33f, 0f, 659.25f, 783.99f, 659.25f, 0f, 523.25f, 0f,
                523.25f, 0f, 659.25f, 783.99f, 1046.5f, 0f, 783.99f, 0f,
                659.25f, 0f, 587.33f, 659.25f, 523.25f, 0f, 0f, 0f
            };
            float[] bassRoots = { 130.81f, 146.83f, 164.81f, 196.00f }; // C3, D3, E3, G3 per bar

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                int step = Mathf.Clamp((int)(t / stepDur), 0, totalSteps - 1);
                float localT = t - step * stepDur;
                int bar = step / 8;

                float sample = 0f;

                // Soft marimba melody pluck
                float mf = melody[step];
                if (mf > 0f)
                {
                    float mEnv = Mathf.Exp(-localT * 10.5f) * Mathf.Clamp01(localT * 140f);
                    sample += (Mathf.Sin(2f * Mathf.PI * mf * localT) * 0.75f + Mathf.Sin(4f * Mathf.PI * mf * localT) * 0.18f) * mEnv * 0.34f;
                }

                // Warm round bass pulse on quarter beats
                if (step % 2 == 0)
                {
                    float bf = bassRoots[bar % bassRoots.Length];
                    float bEnv = Mathf.Exp(-localT * 6.5f) * Mathf.Clamp01(localT * 90f);
                    sample += Mathf.Sin(2f * Mathf.PI * bf * localT) * bEnv * 0.30f;
                }

                // Gentle soft shaker pulse on offbeats
                if (step % 2 == 1 && localT < 0.035f)
                {
                    float hEnv = Mathf.Exp(-localT * 90f);
                    float hash = Mathf.Sin(i * 12.9898f) * 43758.5453f;
                    float noise = (hash - Mathf.Floor(hash)) * 2f - 1f;
                    sample += noise * hEnv * 0.045f;
                }

                data[i] = Mathf.Clamp(sample, -0.8f, 0.8f);
            }

            AudioClip clip = AudioClip.Create("BGM_StackPopLoop", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateComboArpeggioLayerClip()
        {
            // Synchronized 32-step sparkling synth 16th-note pulse that fades in at x5+ Combo!
            const int sr = 22050;
            float bpm = 116f;
            float stepDur = 60f / bpm / 2f;
            const int totalSteps = 32;
            int count = (int)(sr * stepDur * totalSteps);
            float[] data = new float[count];
            float[] arp = { 523.25f, 659.25f, 783.99f, 1046.5f, 783.99f, 659.25f, 587.33f, 783.99f };

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float subDur = stepDur * 0.5f;
                int subStep = (int)(t / subDur);
                float localT = t - subStep * subDur;

                float freq = arp[subStep % arp.Length];
                float env = Mathf.Exp(-localT * 18f) * Mathf.Clamp01(localT * 200f);
                float sig = (Mathf.Sin(2f * Mathf.PI * freq * localT) * 0.65f + Mathf.Sin(6f * Mathf.PI * freq * localT) * 0.15f) * env * 0.42f;

                // Crisp upbeat offbeat shimmer
                if (subStep % 2 == 1 && localT < 0.028f)
                {
                    float hash = Mathf.Sin(i * 78.233f) * 43758.5453f;
                    float noise = (hash - Mathf.Floor(hash)) * 2f - 1f;
                    sig += noise * Mathf.Exp(-localT * 110f) * 0.10f;
                }

                data[i] = Mathf.Clamp(sig, -0.8f, 0.8f);
            }

            AudioClip clip = AudioClip.Create("BGM_ComboArpLayer", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateBombClip()
        {
            const int sr = 44100;
            float dur = 0.36f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 9.5f);
                float freq = Mathf.Lerp(150f, 38f, Mathf.Clamp01(t * 4.5f));
                phase += 2f * Mathf.PI * freq / sr;
                float hash = Mathf.Sin(i * 12.9898f) * 43758.5453f;
                float noise = (hash - Mathf.Floor(hash)) * 2f - 1f;
                data[i] = Mathf.Clamp((Mathf.Sin(phase) * 0.72f + noise * 0.38f * Mathf.Exp(-t * 14f)) * env, -0.95f, 0.95f);
            }
            AudioClip clip = AudioClip.Create("SFX_Bomb", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateMissionClip()
        {
            const int sr = 44100;
            float dur = 0.42f;
            int count = (int)(sr * dur);
            float[] data = new float[count];
            float[] notes = { 659.25f, 783.99f, 1046.5f };
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sr;
                int idx = Mathf.Clamp((int)(t / 0.11f), 0, notes.Length - 1);
                float env = Mathf.Exp(-(t - idx * 0.11f) * 10f);
                data[i] = (Mathf.Sin(2f * Mathf.PI * notes[idx] * t) * 0.75f + Mathf.Sin(4f * Mathf.PI * notes[idx] * t) * 0.2f) * env * 0.65f;
            }
            AudioClip clip = AudioClip.Create("SFX_Mission", count, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
