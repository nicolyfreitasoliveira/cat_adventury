using CatAdventure.Collectibles;
using CatAdventure.Health;
using CatAdventure.Player;
using UnityEngine;

namespace CatAdventure.Core
{
    public sealed class GameAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource effectsSource;
        [SerializeField] private AudioClip music, jump, damage, collect, death;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.3f;
        [SerializeField, Range(0f, 1f)] private float effectsVolume = 0.6f;
        [SerializeField] private PlayerController2D player;
        [SerializeField] private PlayerLifeController life;
        [SerializeField] private Collectible2D[] collectibles;
        [SerializeField] private EnemyContact2D[] enemies = System.Array.Empty<EnemyContact2D>();
        [SerializeField] private AudioClip enemyDefeat;
        public float MusicVolume => musicVolume;
        public float EffectsVolume => effectsVolume;
        private GameSession session;

        public void BindSession(GameSession source)
        {
            session = source;
            if (!session.HasAudioSettings) session.SetAudioVolumes(musicVolume, effectsVolume);
            float savedMusic = session.MusicVolume;
            float savedEffects = session.EffectsVolume;
            SetMusicVolume(savedMusic);
            SetEffectsVolume(savedEffects);
        }

        private void OnEnable()
        {
            player.Jumped += Jump;
            life.Damaged += Damage;
            life.Died += Death;
            foreach (var item in collectibles) item.Collected += Collect;
            foreach (var enemy in enemies) if (enemy != null) enemy.Defeated += EnemyDefeat;
            SetMusicVolume(musicVolume);
            SetEffectsVolume(effectsVolume);
            PlayMusic(music);
        }
        private void OnDisable()
        {
            player.Jumped -= Jump;
            life.Damaged -= Damage;
            life.Died -= Death;
            foreach (var item in collectibles) if (item != null) item.Collected -= Collect;
            foreach (var enemy in enemies) if (enemy != null) enemy.Defeated -= EnemyDefeat;
        }
        public void PlayMusic(AudioClip clip)
        {
            musicSource.clip = clip;
            musicSource.loop = true;
            if (clip != null) musicSource.Play();
        }
        public void PlayEffect(AudioClip clip) { if (clip != null) effectsSource.PlayOneShot(clip); }
        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
            musicSource.volume = musicVolume;
            if (session != null) session.SetAudioVolumes(musicVolume, effectsVolume);
        }
        public void SetEffectsVolume(float value)
        {
            effectsVolume = Mathf.Clamp01(value);
            effectsSource.volume = effectsVolume;
            if (session != null) session.SetAudioVolumes(musicVolume, effectsVolume);
        }
        private void Jump() => PlayEffect(jump);
        private void Damage() => PlayEffect(damage);
        private void Death() => PlayEffect(death);
        private void EnemyDefeat() => PlayEffect(enemyDefeat);
        private void Collect(Vector3 position) => PlayEffect(collect);
    }
}
