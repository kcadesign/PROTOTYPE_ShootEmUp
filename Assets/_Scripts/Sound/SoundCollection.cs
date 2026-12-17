using UnityEngine;

[CreateAssetMenu]
public class SoundCollection : ScriptableObject
{
    public Sound[] Sounds;

    // Play sound when you have a pitch to set
    //public void PlaySound(string soundName, Transform objectTransform, float pitch)
    //{
    //    Sound desiredSound = FindSoundByName(soundName);

    //    if (desiredSound != null && desiredSound.AudioClips.Length > 0)
    //    {
    //        AudioClip randomClip = desiredSound.AudioClips[Random.Range(0, desiredSound.AudioClips.Length)];

    //        // Create a new GameObject to play the sound
    //        GameObject sfxObject = new("sfxObject");
    //        sfxObject.transform.position = objectTransform.position;
    //        //sfxObject.transform.SetParent(objectTransform); // Set parent to the objectTransform
    //        AudioSource audioSource = sfxObject.AddComponent<AudioSource>();

    //        audioSource.outputAudioMixerGroup = desiredSound.AudioMixerGroup;

    //        audioSource.volume = desiredSound.Volume;

    //        // Pitch set here
    //        if (desiredSound.RandomizePitch) desiredSound.Pitch = Random.Range(0.9f, 1.1f);
    //        audioSource.pitch = desiredSound.Pitch;

    //        audioSource.spatialBlend = desiredSound.SpatialBlend;
    //        audioSource.loop = desiredSound.Loop;

    //        audioSource.PlayOneShot(randomClip);

    //        Destroy(sfxObject, randomClip.length);
    //    }
    //    else
    //    {
    //        Debug.LogWarning("Sound not found or no audio clips found for the desired sound.");
    //    }
    //}

    // Play sound standard
    public void PlaySound(string soundName, Transform objectTransform)
    {
        Sound desiredSound = FindSoundByName(soundName);

        if (desiredSound != null && desiredSound.AudioClips.Length > 0)
        {
            AudioClip randomClip = desiredSound.AudioClips[Random.Range(0, desiredSound.AudioClips.Length)];

            // Create a new GameObject to play the sound
            GameObject sfxObject = new("sfxObject");
            sfxObject.transform.position = objectTransform.position;
            //sfxObject.transform.SetParent(objectTransform); // Set parent to the objectTransform
            AudioSource audioSource = sfxObject.AddComponent<AudioSource>();

            audioSource.outputAudioMixerGroup = desiredSound.AudioMixerGroup;

            audioSource.volume = desiredSound.Volume;

            if (desiredSound.RandomizePitch) desiredSound.Pitch = Random.Range(0.9f, 1.1f);
            audioSource.pitch = desiredSound.Pitch;

            audioSource.spatialBlend = desiredSound.SpatialBlend;
            audioSource.loop = desiredSound.Loop;
            audioSource.PlayOneShot(randomClip);

            Destroy(sfxObject, randomClip.length);
        }
        else
        {
            Debug.LogWarning("Sound not found or no audio clips found for the desired sound.");
        }
    }

    // Method to find a Sound by its name
    public Sound FindSoundByName(string name)
    {
        foreach (Sound sound in Sounds)
        {
            if (sound.Name == name)
            {
                return sound;
            }
        }
        // If no matching Sound is found, return null
        return null;
    }

}
