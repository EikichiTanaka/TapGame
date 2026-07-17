using UnityEngine;

/// <summary>
/// 効果音やBGMのアセットがない場合のフォールバック用として、数学的にレトロなシンセ音源の波形データを生成するクラス
/// </summary>
public static class AudioSynth
{
    private const int StandardSampleRate = 44100;
    private const int BgmSampleRate = 22050;
    
    // コアとなる数学およびフォーマット定数
    private const float MathTwo = 2f;
    private const float FloatZero = 0f;
    private const float FloatOne = 1f;
    private const float FloatNegativeOne = -1f;
    private const int IndexZero = 0;
    private const int MonoChannelCount = 1;
    private const float RandomMultiplier = 2f;
    private const float SecondsPerMinute = 60f;
    private const float DivisorTwo = 2f;
    private const float DivisorFour = 4f;

    // 小さな整数のインデックスとステップ
    private const int Index0 = 0;
    private const int Index1 = 1;
    private const int Index2 = 2;
    private const int Index3 = 3;
    private const int Index4 = 4;
    private const int Index5 = 5;
    private const int Index6 = 6;
    private const int Index7 = 7;
    private const int Index8 = 8;
    private const int Index9 = 9;
    private const int Index10 = 10;
    private const int Index11 = 11;
    private const int Index12 = 12;
    private const int Index13 = 13;
    private const int Index14 = 14;
    private const int Index15 = 15;
    private const int Index16 = 16;
    private const int Index17 = 17;
    private const int Index18 = 18;
    private const int Index19 = 19;
    private const int Index20 = 20;
    private const int Index21 = 21;
    private const int Index22 = 22;
    private const int Index23 = 23;
    private const int Index24 = 24;
    private const int Index25 = 25;

    // 音符（Hz単位の周波数）
    private const float NoteE1 = 41.20f;
    private const float NoteF1 = 43.65f;
    private const float NoteG1 = 49.00f;
    private const float NoteA1 = 55.00f;
    private const float NoteC2 = 65.41f;
    private const float NoteD2 = 73.42f;
    private const float NoteG2 = 98.00f;
    
    private const float NoteC3 = 130.81f;
    private const float NoteD3 = 146.83f;
    private const float NoteE3 = 164.81f;
    private const float NoteF3 = 174.61f;
    private const float NoteG3 = 196.00f;
    private const float NoteA3 = 220.00f;
    private const float NoteB3 = 246.94f;
    
    private const float NoteC4 = 261.63f;
    private const float NoteCs4 = 277.18f;
    private const float NoteD4 = 293.66f;
    private const float NoteE4 = 329.63f;
    private const float NoteF4 = 349.23f;
    private const float NoteG4 = 392.00f;
    private const float NoteA4 = 440.00f;
    
    private const float NoteC5 = 523.25f;
    private const float NoteD5 = 587.33f;
    private const float NoteE5 = 659.25f;
    private const float NoteF5 = 698.46f;
    private const float NoteG5 = 783.99f;
    private const float NoteA5 = 880.00f;
    private const float NoteB5 = 987.77f;
    private const float NoteC6 = 1046.50f;

    // ポップ音の定数
    private const float PopDuration = 0.15f;
    private const float PopFreqStart = 800f;
    private const float PopFreqEnd = 150f;

    // きらめき音の定数
    private const float ShineDuration = 0.3f;
    private const float ShineFreq1 = 1000f;
    private const float ShineFreq2 = 1500f;
    private const float ShineFreq3 = 2000f;
    private const float ShineWeight1 = 0.5f;
    private const float ShineWeight2 = 0.3f;
    private const float ShineWeight3 = 0.2f;

    // チャイム音の定数
    private const float ChimeDuration = 0.25f;
    private const float ChimeTimeThreshold = 0.1f;
    private const float ChimeFreq1 = 1200f;
    private const float ChimeFreq2 = 1600f;

    // 爆発音の定数
    private const float ExplosionDuration = 0.4f;
    private const float ExplosionDecay = -8f;

    // ブザー音の定数
    private const float BuzzerDuration = 0.25f;
    private const float BuzzerFreq = 120f;
    private const float BuzzerVolume = 0.4f;

    // ひび割れ音の定数
    private const float CrackDuration = 0.1f;
    private const float CrackDecay = -20f;
    private const float CrackFreq = 4000f;
    private const float CrackNoiseWeight = 0.7f;
    private const float CrackToneWeight = 0.3f;
    private const float CrackVolume = 0.5f;

    // シンプルBGMの定数
    private const float SimpleBgmDuration = 4.0f;
    private const float SimpleBgmNoteDuration = 0.5f;
    private const float SimpleBgmDecay = -4f;
    private const float SimpleBgmVolume = 0.15f;

    // フューチャーファンクBGMの定数
    private const float FutureFunkBeatsPerMinute = 125f;
    private const float FutureFunkBeatsPerBar = 4f;
    private const float FutureFunkLoopBars = 8f;
    private const int FutureFunkLoopBarsInt = 8;
    private const float FutureFunkKickFreq = 55f;
    private const float FutureFunkKickPitchDecay = -15f;
    private const float FutureFunkKickPitchAmount = 5f;
    private const float FutureFunkKickVolumeDecay = -8f;
    private const float FutureFunkKickNoiseDecay = -100f;
    private const float FutureFunkKickNoiseVolume = 0.1f;
    private const float FutureFunkSnareThreshold = 0.2f;
    private const float FutureFunkSnareNoiseWeight = 0.8f;
    private const float FutureFunkSnareFreq = 250f;
    private const float FutureFunkSnareToneWeight = 0.2f;
    private const float FutureFunkSnareDecay = -12f;
    private const float FutureFunkSnareVolume = 0.5f;
    private const float FutureFunkHatThreshold = 0.06f;
    private const float FutureFunkHatDecay = -50f;
    private const float FutureFunkHatVolume = 0.12f;
    private const float FutureFunkBassDecay = -10f;
    private const float FutureFunkBassVolume = 0.35f;
    private const int FutureFunkChordSteps = 16;
    private const float FutureFunkChordDecay = -10f;
    private const float FutureFunkChordNoteVolume = 0.08f;
    private const float FutureFunkMasterVolume = 0.25f;

    // サーモンラン風BGMの定数
    private const float SalmonRunBeatsPerMinute = 135f;
    private const int SalmonRunKickGroupSize = 4;
    private const float SalmonRunKickThreshold = 0.4f;
    private const float SalmonRunKickFreq = 60f;
    private const float SalmonRunKickPitchDecay = -18f;
    private const float SalmonRunKickPitchAmount = 6f;
    private const float SalmonRunKickVolumeDecay = -8f;
    private const float SalmonRunKickNoiseDecay = -120f;
    private const float SalmonRunKickNoiseVolume = 0.12f;
    private const float SalmonRunSnareThreshold = 0.18f;
    private const float SalmonRunSnareNoiseWeight = 0.7f;
    private const float SalmonRunSnareFreq = 220f;
    private const float SalmonRunSnareToneWeight = 0.3f;
    private const float SalmonRunSnareDecay = -14f;
    private const float SalmonRunSnareVolume = 0.4f;
    private const float SixteenthNoteFraction = 0.5f;
    private const float SalmonRunHatThreshold = 0.05f;
    private const float SalmonRunHatDecay = -60f;
    private const float SalmonRunHatVolume = 0.1f;
    private const float SalmonRunBassDecay = -10f;
    private const float SalmonRunBassVolume = 0.35f;
    private const float SalmonRunBassSawWeight = 0.7f;
    private const float SalmonRunBassTriWeight = 0.3f;
    private const float SalmonRunMelodyPulseHigh = 0.3f;
    private const float SalmonRunMelodyPulseLow = -0.3f;
    private const float SalmonRunMelodyDecay = -15f;
    private const float SalmonRunMelodyVolume = 0.18f;
    private const float SalmonRunChordToneVolume = 0.05f;
    private const float SalmonRunChordEnvBase = 0.4f;
    private const float SalmonRunChordEnvAmount = 0.6f;
    private const float SalmonRunChordEnvDecay = -1.2f;
    private const float SalmonRunSweepVolume = 0.25f;
    private const int SalmonRunFillStartStep = 8;
    private const float SalmonRunFillThreshold = 0.15f;
    private const float SalmonRunFillDecay = -20f;
    private const float SalmonRunAccentThreshold = 0.25f;
    private const float SalmonRunAccentFreqMultiplier = 0.5f;
    private const float SalmonRunAccentNoiseDecay = -50f;
    private const float SalmonRunAccentNoiseVolume = 0.5f;
    private const float SalmonRunAccentToneWeight = 0.7f;
    private const float SalmonRunAccentDecay = -15f;
    private const float SalmonRunAccentVolume = 0.35f;
    private const float SalmonRunCrashDuration = 2.0f;
    private const float SalmonRunCrashDecay = -1.5f;
    private const float SalmonRunCrashVolume = 0.4f;
    private const float SalmonRunMasterVolume = 0.22f;

    // LoFi BGMの定数
    private const float LoFiBeatsPerMinute = 120f;
    private const float LoFiBeatsPerBar = 4f;
    private const float LoFiLoopBars = 4f;
    private const int LoFiLoopBarsInt = 4;
    private const float LoFiKickFreq = 55f;
    private const float LoFiKickPitchDecay = -16f;
    private const float LoFiKickPitchAmount = 5f;
    private const float LoFiKickVolumeDecay = -8f;
    private const float LoFiKickNoiseDecay = -100f;
    private const float LoFiKickNoiseVolume = 0.1f;
    private const float LoFiSnareThreshold = 0.15f;
    private const float LoFiSnareNoiseWeight = 0.75f;
    private const float LoFiSnareFreq = 350f;
    private const float LoFiSnareToneWeight = 0.25f;
    private const float LoFiSnareDecay = -16f;
    private const float LoFiSnareVolume = 0.35f;
    private const float LoFiHatThreshold = 0.08f;
    private const float LoFiHatDecay = -35f;
    private const float LoFiHatVolume = 0.12f;
    private const float LoFiBassPitchMultiplier = 1.5f;
    private const float LoFiBassDecay = -12f;
    private const float LoFiBassVolume = 0.35f;
    private const int LoFiMelodySteps = 16;
    private const float LoFiMelodyDecay = -18f;
    private const float LoFiMelodyVolume = 0.15f;
    private const float LoFiChordToneVolume = 0.04f;
    private const float LoFiChordEnvBase = 0.5f;
    private const float LoFiChordEnvAmount = 0.5f;
    private const float LoFiChordEnvDecay = -1.2f;
    private const float LoFiMasterVolume = 0.22f;

    // タイムアップジングルの定数
    private const float TimeUpDuration = 4.0f;
    private const float TimeUpDropFreq = 150f;
    private const float TimeUpDropFreqDecay = -4f;
    private const float TimeUpDropEnvDecay = -1.2f;
    private const float TimeUpDropGain = 1.5f;
    private const float TimeUpDropClipMin = -0.6f;
    private const float TimeUpDropClipMax = 0.6f;
    private const float TimeUpCymbalTone1Freq = 400f;
    private const float TimeUpCymbalTone2Freq = 1250f;
    private const float TimeUpCymbalEnvDecay = -0.9f;
    private const float TimeUpCymbalNoiseWeight = 0.7f;
    private const float TimeUpCymbalToneWeight = 0.3f;
    private const float TimeUpCymbalVolume = 0.4f;
    private const float TimeUpMasterVolume = 0.7f;

    /// <summary>
    /// 周波数が急激に下降するサイン波を生成し、泡が弾けるようなポップ音を作成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreatePopSound()
    {
        // 波形全体のサンプル数を計算し、配列を確保します
        int sampleCount = (int)(StandardSampleRate * PopDuration);
        float[] samples = new float[sampleCount];

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / StandardSampleRate;
            float frequency = Mathf.Lerp(PopFreqStart, PopFreqEnd, time / PopDuration);
            float phase = MathTwo * Mathf.PI * frequency * time;
            
            // サイン波を生成し、時間経過と共に音量を減衰させます
            samples[i] = Mathf.Sin(phase) * (FloatOne - (time / PopDuration));
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("Synth_Pop", sampleCount, MonoChannelCount, StandardSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// 高周波のサイン波を複数ブレンドし、金属的で綺麗なきらめき音を生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateShineSound()
    {
        // 波形全体のサンプル数を計算し、配列を確保します
        int sampleCount = (int)(StandardSampleRate * ShineDuration);
        float[] samples = new float[sampleCount];

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / StandardSampleRate;
            float envelope = FloatOne - (time / ShineDuration);
            
            // 複数の倍音を合成してきらめきを表現します
            float value1 = Mathf.Sin(MathTwo * Mathf.PI * ShineFreq1 * time);
            float value2 = Mathf.Sin(MathTwo * Mathf.PI * ShineFreq2 * time);
            float value3 = Mathf.Sin(MathTwo * Mathf.PI * ShineFreq3 * time);
            
            samples[i] = (value1 * ShineWeight1 + value2 * ShineWeight2 + value3 * ShineWeight3) * envelope;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("Synth_Shine", sampleCount, MonoChannelCount, StandardSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// 高音の2つの電子音を連続で鳴らし、時計のチャイム（時間追加の音）を生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateChimeSound()
    {
        // 波形全体のサンプル数を計算し、配列を確保します
        int sampleCount = (int)(StandardSampleRate * ChimeDuration);
        float[] samples = new float[sampleCount];

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / StandardSampleRate;
            float envelope = FloatOne - (time / ChimeDuration);
            
            // 時間経過で周波数を切り替えてチャイムを表現します
            float frequency = (time < ChimeTimeThreshold) ? ChimeFreq1 : ChimeFreq2;
            float phase = MathTwo * Mathf.PI * frequency * time;
            
            samples[i] = Mathf.Sin(phase) * envelope;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("Synth_Chime", sampleCount, MonoChannelCount, StandardSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// ホワイトノイズに急激な指数関数的減衰をかけ、爆発音を生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateExplosionSound()
    {
        // 波形全体のサンプル数を計算し、配列を確保します
        int sampleCount = (int)(StandardSampleRate * ExplosionDuration);
        float[] samples = new float[sampleCount];

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / StandardSampleRate;
            float envelope = Mathf.Exp(ExplosionDecay * (time / ExplosionDuration));
            
            // ノイズ成分にエンベロープをかけて爆発音を表現します
            float noise = Random.value * RandomMultiplier + FloatNegativeOne;
            samples[i] = noise * envelope;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("Synth_Explosion", sampleCount, MonoChannelCount, StandardSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// 低周波の矩形波を減衰させ、ミスタップ時の警告ブザー音を生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateBuzzerSound()
    {
        // 波形全体のサンプル数を計算し、配列を確保します
        int sampleCount = (int)(StandardSampleRate * BuzzerDuration);
        float[] samples = new float[sampleCount];

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / StandardSampleRate;
            float envelope = FloatOne - (time / BuzzerDuration);
            
            // 低周波のサイン波を符号化して矩形波を作りブザー音を表現します
            float value = Mathf.Sign(Mathf.Sin(MathTwo * Mathf.PI * BuzzerFreq * time));
            samples[i] = value * envelope * BuzzerVolume;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("Synth_Buzzer", sampleCount, MonoChannelCount, StandardSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// 高周波のノイズと鋭いアタック音を合成し、ガラスにヒビが入る「ピキッ」という音を生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateCrackSound()
    {
        // 波形全体のサンプル数を計算し、配列を確保します
        int sampleCount = (int)(StandardSampleRate * CrackDuration);
        float[] samples = new float[sampleCount];

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / StandardSampleRate;
            float envelope = Mathf.Exp(CrackDecay * time);
            
            // 高周波ノイズと少しのサイン波を混ぜてガラスのヒビ割れ音を表現します
            float noise = Random.value * RandomMultiplier + FloatNegativeOne;
            float tone = Mathf.Sin(MathTwo * Mathf.PI * CrackFreq * time);
            
            samples[i] = (noise * CrackNoiseWeight + tone * CrackToneWeight) * envelope * CrackVolume;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("Synth_Crack", sampleCount, MonoChannelCount, StandardSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// レトロな電子音のメロディ（8音階のループ）を合成して、ゲーム中のBGMを生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateBgmSound()
    {
        // 波形全体のサンプル数を計算し、配列を確保します
        int sampleCount = (int)(BgmSampleRate * SimpleBgmDuration);
        float[] samples = new float[sampleCount];

        // メロディの周波数配列を定義します
        float[] melody = { NoteC4, NoteD4, NoteE4, NoteF4, NoteG4, NoteF4, NoteE4, NoteD4 };

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / BgmSampleRate;
            
            // 音符のインデックスを計算し対応する周波数を取得します
            int noteIndex = (int)(time / SimpleBgmNoteDuration) % melody.Length;
            float frequency = melody[noteIndex];
            
            float phase = MathTwo * Mathf.PI * frequency * time;
            float value = Mathf.Sin(phase);
            float noteTime = time % SimpleBgmNoteDuration;
            float envelope = Mathf.Exp(SimpleBgmDecay * noteTime);
            
            samples[i] = value * envelope * SimpleBgmVolume;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("Synth_BGM", sampleCount, MonoChannelCount, BgmSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// フューチャーファンク/エレクトロスウィング風の弾むビート、オクターブベース、コード進行を合成したBGMを生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateFutureFunkBgm()
    {
        // テンポと拍の長さを計算します
        float beatDuration = SecondsPerMinute / FutureFunkBeatsPerMinute;
        float barDuration = beatDuration * FutureFunkBeatsPerBar;
        float loopDuration = barDuration * FutureFunkLoopBars;
        
        int sampleCount = (int)(BgmSampleRate * loopDuration);
        float[] samples = new float[sampleCount];

        // 複数のコード構成音を定義します
        float[][] chords = new float[][] {
            new float[] { NoteD3, NoteF3, NoteA3, NoteC4 },
            new float[] { NoteG3, NoteB3, NoteD4, NoteF4 },
            new float[] { NoteC3, NoteE3, NoteG3, NoteB3 },
            new float[] { NoteA3, NoteC4, NoteE4, NoteG4 },
            new float[] { NoteD3, NoteF3, NoteA3, NoteC4 },
            new float[] { NoteG3, NoteB3, NoteD4, NoteF4 },
            new float[] { NoteC3, NoteE3, NoteG3, NoteB3 },
            new float[] { NoteA3, NoteCs4, NoteE4, NoteG4 }
        };

        // ベース用のルート音を定義します
        float[] rootNotes = new float[] { NoteD2, NoteG2, NoteC2, NoteA1, NoteD2, NoteG2, NoteC2, NoteA1 };

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / BgmSampleRate;
            float barTime = time % barDuration;
            int barIndex = (int)(time / barDuration) % FutureFunkLoopBarsInt;

            // キックドラムの音を生成します
            float timeBeat = time % beatDuration;
            float kick = Mathf.Sin(MathTwo * Mathf.PI * FutureFunkKickFreq * timeBeat - Mathf.Exp(FutureFunkKickPitchDecay * timeBeat) * FutureFunkKickPitchAmount) * Mathf.Exp(FutureFunkKickVolumeDecay * timeBeat);
            kick += (Random.value * RandomMultiplier + FloatNegativeOne) * Mathf.Exp(FutureFunkKickNoiseDecay * timeBeat) * FutureFunkKickNoiseVolume;

            // スネアドラムの音を生成します
            float timeSnare = (time + beatDuration) % (beatDuration * DivisorTwo);
            float snare = FloatZero;
            if (timeSnare < FutureFunkSnareThreshold)
            {
                float noise = Random.value * RandomMultiplier + FloatNegativeOne;
                snare = (noise * FutureFunkSnareNoiseWeight + Mathf.Sin(MathTwo * Mathf.PI * FutureFunkSnareFreq * timeSnare) * FutureFunkSnareToneWeight) * Mathf.Exp(FutureFunkSnareDecay * timeSnare) * FutureFunkSnareVolume;
            }

            // ハイハットの音を生成します
            float timeHat = (time + beatDuration / DivisorTwo) % beatDuration;
            float hat = FloatZero;
            if (timeHat < FutureFunkHatThreshold)
            {
                hat = (Random.value * RandomMultiplier + FloatNegativeOne) * Mathf.Exp(FutureFunkHatDecay * timeHat) * FutureFunkHatVolume;
            }

            // 跳ねるリズムのベースラインを生成します
            float timeBass = timeBeat % (beatDuration / DivisorTwo);
            int stepIndex = (int)(time / (beatDuration / DivisorTwo)) % FutureFunkLoopBarsInt;
            float baseFrequency = rootNotes[barIndex];
            if (stepIndex % Index2 != Index0) baseFrequency *= MathTwo;
            
            float phaseBass = MathTwo * Mathf.PI * baseFrequency * time;
            float triangleBass = Mathf.Abs((phaseBass % (MathTwo * Mathf.PI)) / Mathf.PI - FloatOne) * MathTwo - FloatOne;
            float bassValue = triangleBass * Mathf.Exp(FutureFunkBassDecay * timeBass) * FutureFunkBassVolume;

            // コードカッティング音を生成します
            int patternStep = (int)(barTime / (beatDuration / DivisorFour)) % FutureFunkChordSteps;
            float timeChord = barTime % (beatDuration / DivisorFour);
            float chordEnvelope = FloatZero;
            bool playChord = false;
            
            if (patternStep == Index2 || patternStep == Index5 || patternStep == Index8 || patternStep == Index11 || patternStep == Index14)
            {
                playChord = true;
                chordEnvelope = Mathf.Exp(FutureFunkChordDecay * timeChord);
            }
            
            float chordValue = FloatZero;
            if (playChord)
            {
                float[] currentChord = chords[barIndex];
                foreach (float note in currentChord)
                {
                    float phaseNote = MathTwo * Mathf.PI * note * time;
                    float sawtoothNote = FloatOne - (MathTwo * (phaseNote % (MathTwo * Mathf.PI)) / (MathTwo * Mathf.PI));
                    chordValue += sawtoothNote * FutureFunkChordNoteVolume;
                }
                chordValue *= chordEnvelope;
            }

            // 全ての音を合成してマスターボリュームで調整します
            samples[i] = (kick + snare + hat + bassValue + chordValue) * FutureFunkMasterVolume;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("FutureFunk_BGM", sampleCount, MonoChannelCount, BgmSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// ゲームシーン用に、スプラトゥーンのサーモンランの極めて複雑な変拍子を完全に解析・再現したBGMを生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateSalmonRunStyleBgm()
    {
        // テンポと音符の長さを計算します
        float quarterNoteDuration = SecondsPerMinute / SalmonRunBeatsPerMinute;
        float eighthNoteDuration = quarterNoteDuration / DivisorTwo;

        // 拍子の変化パターンを定義します
        int[] eighthsPerBar = new int[] { Index8, Index9, Index10, Index11, Index12, Index13, Index14, Index15, Index16, Index17, Index18, Index19, Index20, Index21, Index22, Index23, Index24, Index25, Index16 };
        int totalEighths = IndexZero;
        foreach (int eighthCount in eighthsPerBar) totalEighths += eighthCount;

        float loopDuration = totalEighths * eighthNoteDuration;
        
        int sampleCount = (int)(BgmSampleRate * loopDuration);
        float[] samples = new float[sampleCount];

        // 和音の進行パターンを定義します
        float[][] chords = new float[][] {
            new float[] { NoteA3, NoteC4, NoteE4 },
            new float[] { NoteF3, NoteA3, NoteC4 },
            new float[] { NoteC3, NoteE3, NoteG3 },
            new float[] { NoteG3, NoteB3, NoteD4 }
        };

        // ベース音のルートを定義します
        float[] rootNotes = new float[] { NoteA1, NoteF1, NoteC2, NoteG1 };
        
        // メロディのスケールを定義します
        float[] melodyScale = new float[] { NoteA4, NoteC5, NoteD5, NoteE5, NoteG5, NoteA5, NoteC6 };

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / BgmSampleRate;
            
            // 全体の8分音符の進行位置を計算します
            float progressEighths = (time / eighthNoteDuration) % totalEighths;
            int stepIndex = (int)progressEighths;
            float timeStep = progressEighths % FloatOne;

            // 現在の進行位置から小節と拍のインデックスを算出します
            int temporaryEighths = stepIndex;
            int barIndex = IndexZero;
            int barStepIndex = IndexZero;
            for (int barEighths = IndexZero; barEighths < eighthsPerBar.Length; barEighths++)
            {
                if (temporaryEighths < eighthsPerBar[barEighths])
                {
                    barIndex = barEighths;
                    barStepIndex = temporaryEighths;
                    break;
                }
                temporaryEighths -= eighthsPerBar[barEighths];
            }

            int currentBarEighths = eighthsPerBar[barIndex];
            int chordIndex = barIndex % chords.Length;

            // キックドラムのタイミングを計算し音を生成します
            int lastKickStep = barStepIndex - (barStepIndex % SalmonRunKickGroupSize);
            if (barStepIndex == IndexZero) lastKickStep = IndexZero;
            float timeKick = ((barStepIndex - lastKickStep) + timeStep) * eighthNoteDuration;
            
            float kick = FloatZero;
            if (timeKick < SalmonRunKickThreshold)
            {
                kick = Mathf.Sin(MathTwo * Mathf.PI * SalmonRunKickFreq * timeKick - Mathf.Exp(SalmonRunKickPitchDecay * timeKick) * SalmonRunKickPitchAmount) * Mathf.Exp(SalmonRunKickVolumeDecay * timeKick);
                kick += (Random.value * RandomMultiplier + FloatNegativeOne) * Mathf.Exp(SalmonRunKickNoiseDecay * timeKick) * SalmonRunKickNoiseVolume;
            }

            // スネアドラムのタイミングを計算し音を生成します
            int lastSnareStep = FloatNegativeOne > FloatZero ? IndexZero : -Index1;
            if (barStepIndex >= Index2)
            {
                lastSnareStep = barStepIndex - ((barStepIndex - Index2) % SalmonRunKickGroupSize);
            }
            
            float snare = FloatZero;
            if (lastSnareStep >= IndexZero && barStepIndex != IndexZero)
            {
                float timeSnare = ((barStepIndex - lastSnareStep) + timeStep) * eighthNoteDuration;
                if (timeSnare < SalmonRunSnareThreshold)
                {
                    float noise = Random.value * RandomMultiplier + FloatNegativeOne;
                    snare = (noise * SalmonRunSnareNoiseWeight + Mathf.Sin(MathTwo * Mathf.PI * SalmonRunSnareFreq * GetTimeSnareToUse(timeSnare)) * SalmonRunSnareToneWeight) * Mathf.Exp(SalmonRunSnareDecay * timeSnare) * SalmonRunSnareVolume;
                }
            }

            // ハイハットの音を生成します
            float hat = FloatZero;
            if (timeStep >= SixteenthNoteFraction)
            {
                float timeHat = (timeStep - SixteenthNoteFraction) * eighthNoteDuration;
                if (timeHat < SalmonRunHatThreshold)
                {
                    hat = (Random.value * RandomMultiplier + FloatNegativeOne) * Mathf.Exp(SalmonRunHatDecay * timeHat) * SalmonRunHatVolume;
                }
            }

            // ベースの音を生成します
            float timeBass = timeStep * eighthNoteDuration;
            float baseFrequency = rootNotes[chordIndex];
            
            if (barStepIndex % Index2 != IndexZero) baseFrequency *= MathTwo;
            
            float phaseBass = MathTwo * Mathf.PI * baseFrequency * time;
            float sawtoothBass = FloatOne - (MathTwo * (phaseBass % (MathTwo * Mathf.PI)) / (MathTwo * Mathf.PI));
            float triangleBass = Mathf.Abs((phaseBass % (MathTwo * Mathf.PI)) / Mathf.PI - FloatOne) * MathTwo - FloatOne;
            float bassValue = (sawtoothBass * SalmonRunBassSawWeight + triangleBass * SalmonRunBassTriWeight) * Mathf.Exp(SalmonRunBassDecay * timeBass) * SalmonRunBassVolume;

            // メロディのフレーズを生成します
            float timeSixteenth = (timeStep % SixteenthNoteFraction) * eighthNoteDuration;
            int melodyStep = stepIndex * Index2 + (timeStep >= SixteenthNoteFraction ? Index1 : IndexZero);
            
            // メロディのインデックスパターンを定義します
            int[] notePattern = new int[] { Index0, Index2, Index4, Index3, Index1, Index6, Index2, Index4, Index0, Index5, Index2, Index6, Index4, Index1, Index3, Index2, Index5 };
            float noteFrequency = melodyScale[notePattern[melodyStep % notePattern.Length] % melodyScale.Length];
            
            float phaseMelody = MathTwo * Mathf.PI * noteFrequency * time;
            float pulseMelody = Mathf.Sin(phaseMelody) > FloatZero ? SalmonRunMelodyPulseHigh : SalmonRunMelodyPulseLow;
            float melodyEnvelope = Mathf.Exp(SalmonRunMelodyDecay * timeSixteenth);
            float melodyValue = pulseMelody * melodyEnvelope * SalmonRunMelodyVolume;

            // 背景のシンセパッド音を生成します
            float chordValue = FloatZero;
            float[] currentChord = chords[chordIndex];
            foreach (float note in currentChord)
            {
                chordValue += Mathf.Sin(MathTwo * Mathf.PI * note * MathTwo * time) * SalmonRunChordToneVolume;
            }
            float pulseTime = (barStepIndex % SalmonRunKickGroupSize) * eighthNoteDuration + timeStep * eighthNoteDuration;
            float padEnvelope = SalmonRunChordEnvBase + SalmonRunChordEnvAmount * Mathf.Exp(SalmonRunChordEnvDecay * pulseTime);
            chordValue *= padEnvelope;

            // 最後の小節でフィルインとスイープ音を生成します
            float sweep = FloatZero;
            if (barIndex == eighthsPerBar.Length - Index1)
            {
                float barProgress = ((float)barStepIndex + timeStep) / currentBarEighths;
                float noise = Random.value * RandomMultiplier + FloatNegativeOne;
                sweep = noise * Mathf.Pow(barProgress, MathTwo) * SalmonRunSweepVolume;

                if (barStepIndex >= SalmonRunFillStartStep)
                {
                    float timeFill = timeStep * eighthNoteDuration;
                    if (timeFill < SalmonRunFillThreshold)
                    {
                        snare += (noise * SalmonRunSnareNoiseWeight + Mathf.Sin(MathTwo * Mathf.PI * SalmonRunSnareFreq * GetTimeSnareToUse(timeFill)) * SalmonRunSnareToneWeight) * Mathf.Exp(SalmonRunFillDecay * timeFill) * SalmonRunSnareVolume * barProgress;
                    }
                }
            }

            // 小節の切り替わりを強調するアクセント音を生成します
            float barAccent = FloatZero;
            if (barStepIndex == Index0)
            {
                float timeAccent = timeStep * eighthNoteDuration;
                if (timeAccent < SalmonRunAccentThreshold)
                {
                    float stab = FloatZero;
                    foreach (float note in currentChord)
                    {
                        float frequency = note * SalmonRunAccentFreqMultiplier;
                        stab += (Mathf.Sin(MathTwo * Mathf.PI * frequency * timeAccent) > FloatZero ? FloatOne : FloatNegativeOne);
                    }
                    stab /= currentChord.Length;
                    
                    float punch = (Random.value * RandomMultiplier + FloatNegativeOne) * Mathf.Exp(SalmonRunAccentNoiseDecay * timeAccent) * SalmonRunAccentNoiseVolume;
                    barAccent = (stab * SalmonRunAccentToneWeight + punch) * Mathf.Exp(SalmonRunAccentDecay * timeAccent) * SalmonRunAccentVolume;
                }
            }

            // ループ頭でクラッシュシンバルを鳴らします
            float crash = FloatZero;
            float timeCrash = progressEighths * eighthNoteDuration;
            if (timeCrash < SalmonRunCrashDuration)
            {
                float noise = Random.value * RandomMultiplier + FloatNegativeOne;
                crash = noise * Mathf.Exp(SalmonRunCrashDecay * timeCrash) * SalmonRunCrashVolume;
            }

            // 全ての音を合成してマスターボリュームで調整します
            samples[i] = (kick + snare + hat + bassValue + melodyValue + chordValue + sweep + crash + barAccent) * SalmonRunMasterVolume;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("ChiptuneUndonkon_BGM", sampleCount, MonoChannelCount, BgmSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// リザルト画面用に、プレイ後の達成感を高める明るく爽快なフューチャーポップ風BGMを生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateLoFiBgm()
    {
        // テンポと拍の長さを計算します
        float beatDuration = SecondsPerMinute / LoFiBeatsPerMinute;
        float barDuration = beatDuration * LoFiBeatsPerBar;
        float loopDuration = barDuration * LoFiLoopBars;
        
        int sampleCount = (int)(BgmSampleRate * loopDuration);
        float[] samples = new float[sampleCount];

        // 複数のコード構成音を定義します
        float[][] chords = new float[][] {
            new float[] { NoteF3, NoteA3, NoteC4, NoteE4 },
            new float[] { NoteG3, NoteB3, NoteD4, NoteG4 },
            new float[] { NoteE3, NoteG3, NoteB3, NoteD4 },
            new float[] { NoteA3, NoteC4, NoteE4, NoteG4 }
        };

        // ベース用のルート音を定義します
        float[] rootNotes = new float[] { NoteF1, NoteG1, NoteE1, NoteA1 };

        // メロディのスケールを定義します
        float[] melodyScale = new float[] { NoteC5, NoteD5, NoteE5, NoteF5, NoteG5, NoteA5, NoteB5 };

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / BgmSampleRate;
            float barTime = time % barDuration;
            int barIndex = (int)(time / barDuration) % LoFiLoopBarsInt;

            // キックドラムの音を生成します
            float timeBeat = time % beatDuration;
            float kick = Mathf.Sin(MathTwo * Mathf.PI * LoFiKickFreq * timeBeat - Mathf.Exp(LoFiKickPitchDecay * timeBeat) * LoFiKickPitchAmount) * Mathf.Exp(LoFiKickVolumeDecay * timeBeat);
            kick += (Random.value * RandomMultiplier + FloatNegativeOne) * Mathf.Exp(LoFiKickNoiseDecay * timeBeat) * LoFiKickNoiseVolume;

            // スネアドラムの音を生成します
            float timeSnare = (time + beatDuration) % (beatDuration * DivisorTwo);
            float snare = FloatZero;
            if (timeSnare < LoFiSnareThreshold)
            {
                float noise = Random.value * RandomMultiplier + FloatNegativeOne;
                snare = (noise * LoFiSnareNoiseWeight + Mathf.Sin(MathTwo * Mathf.PI * LoFiSnareFreq * timeSnare) * LoFiSnareToneWeight) * Mathf.Exp(LoFiSnareDecay * timeSnare) * LoFiSnareVolume;
            }

            // ハイハットの音を生成します
            float timeHat = (time + beatDuration / DivisorTwo) % beatDuration;
            float hat = FloatZero;
            if (timeHat < LoFiHatThreshold)
            {
                hat = (Random.value * RandomMultiplier + FloatNegativeOne) * Mathf.Exp(LoFiHatDecay * timeHat) * LoFiHatVolume;
            }

            // 軽やかに動くディスコベースを生成します
            float timeBass = timeBeat % (beatDuration / DivisorTwo);
            int stepIndex = (int)(time / (beatDuration / DivisorTwo)) % FutureFunkLoopBarsInt;
            float baseFrequency = rootNotes[barIndex];
            
            if (stepIndex == Index2 || stepIndex == Index3 || stepIndex == Index6 || stepIndex == Index7)
            {
                baseFrequency *= LoFiBassPitchMultiplier;
            }
            else if (stepIndex % Index2 != Index0)
            {
                baseFrequency *= MathTwo;
            }

            float phaseBass = MathTwo * Mathf.PI * baseFrequency * time;
            float triangleBass = Mathf.Abs((phaseBass % (MathTwo * Mathf.PI)) / Mathf.PI - FloatOne) * MathTwo - FloatOne;
            float bassValue = triangleBass * Mathf.Exp(LoFiBassDecay * timeBass) * LoFiBassVolume;

            // メロディのフレーズを生成します
            float timeStep = time % (beatDuration / DivisorFour);
            int melodyStep = (int)(time / (beatDuration / DivisorFour)) % LoFiMelodySteps;
            
            // メロディの音程パターンを定義します
            int[] notePattern = new int[] { Index0, Index2, Index4, Index6, Index7, Index5, Index4, Index2, Index0, Index3, Index5, Index7, Index6, Index4, Index2, Index0 };
            float noteFrequency = melodyScale[notePattern[melodyStep] % melodyScale.Length];

            float phaseMelody = MathTwo * Mathf.PI * noteFrequency * time;
            float triangleMelody = Mathf.Abs((phaseMelody % (MathTwo * Mathf.PI)) / Mathf.PI - FloatOne) * MathTwo - FloatOne;
            float melodyEnvelope = Mathf.Exp(LoFiMelodyDecay * timeStep);
            float melodyValue = triangleMelody * melodyEnvelope * LoFiMelodyVolume;

            // 背景のシンセパッド音を生成します
            float chordValue = FloatZero;
            float[] currentChord = chords[barIndex];
            foreach (float note in currentChord)
            {
                chordValue += Mathf.Sin(MathTwo * Mathf.PI * note * time) * LoFiChordToneVolume;
            }
            float padEnvelope = LoFiChordEnvBase + LoFiChordEnvAmount * Mathf.Exp(LoFiChordEnvDecay * barTime);
            chordValue *= padEnvelope;

            // 全ての音を合成してマスターボリュームで調整します
            samples[i] = (kick + snare + hat + bassValue + melodyValue + chordValue) * LoFiMasterVolume;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("FuturePopBgm_Result", sampleCount, MonoChannelCount, BgmSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }

    /// <summary>
    /// スネア用のローカルヘルパー
    /// </summary>
    /// <param name="time">時間</param>
    /// <returns>調整された時間</returns>
    private static float GetTimeSnareToUse(float time)
    {
        // 入力された時間をそのまま返却します
        return time;
    }

    /// <summary>
    /// ゲーム終了時に鳴らす専用ジングルを生成します。
    /// </summary>
    /// <returns>生成されたAudioClip</returns>
    public static AudioClip CreateTimeUpJingle()
    {
        // 波形全体のサンプル数を計算し、配列を確保します
        int sampleCount = (int)(BgmSampleRate * TimeUpDuration);
        float[] samples = new float[sampleCount];

        // 各サンプルの波形データを数学的に生成します
        for (int i = IndexZero; i < sampleCount; i++)
        {
            float time = (float)i / BgmSampleRate;
            
            // ピッチが急降下する重低音を生成します
            float dropFrequency = TimeUpDropFreq * Mathf.Exp(TimeUpDropFreqDecay * time);
            float dropEnvelope = Mathf.Exp(TimeUpDropEnvDecay * time);
            float drop = Mathf.Sin(MathTwo * Mathf.PI * dropFrequency * time) * dropEnvelope;
            drop = Mathf.Clamp(drop * TimeUpDropGain, TimeUpDropClipMin, TimeUpDropClipMax);

            // 残響のあるクラッシュシンバルを生成します
            float noise = Random.value * RandomMultiplier + FloatNegativeOne;
            float metallic = Mathf.Sin(MathTwo * Mathf.PI * TimeUpCymbalTone1Freq * time) + Mathf.Sin(MathTwo * Mathf.PI * TimeUpCymbalTone2Freq * time);
            float cymbalEnvelope = Mathf.Exp(TimeUpCymbalEnvDecay * time);
            float cymbal = (noise * TimeUpCymbalNoiseWeight + metallic * TimeUpCymbalToneWeight) * cymbalEnvelope * TimeUpCymbalVolume;

            // 全ての音を合成してマスターボリュームで調整します
            samples[i] = (drop + cymbal) * TimeUpMasterVolume;
        }

        // 生成した波形データからAudioClipを作成して返却します
        AudioClip clip = AudioClip.Create("TimeUpCrash", sampleCount, MonoChannelCount, BgmSampleRate, false);
        clip.SetData(samples, IndexZero);
        return clip;
    }
}
