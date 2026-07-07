using UnityEngine;
// 効果音やBGMのアセットがない場合のフォールバック用として、数学的にレトロなシンセ音源の波形データを生成するクラス
public static class AudioSynth
{
    private const int StandardSampleRate = 44100;
    private const int BgmSampleRate = 22050;
    // 周波数が急激に下降するサイン波を生成し、泡が弾けるようなポップ音を作成します。
    public static AudioClip CreatePopSound()
    {
        float duration = 0.15f;
        int sampleCount = (int)(StandardSampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / StandardSampleRate;
            float freq = Mathf.Lerp(800f, 150f, t / duration);
            float phase = 2f * Mathf.PI * freq * t;
            samples[i] = Mathf.Sin(phase) * (1f - (t / duration));
        }

        AudioClip clip = AudioClip.Create("Synth_Pop", sampleCount, 1, StandardSampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
    // 高周波のサイン波を複数ブレンドし、金属的で綺麗なきらめき音を生成します。
    public static AudioClip CreateShineSound()
    {
        float duration = 0.3f;
        int sampleCount = (int)(StandardSampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / StandardSampleRate;
            float envelope = 1f - (t / duration);
            
            // 複数の倍音を合成
            float val1 = Mathf.Sin(2f * Mathf.PI * 1000f * t);
            float val2 = Mathf.Sin(2f * Mathf.PI * 1500f * t);
            float val3 = Mathf.Sin(2f * Mathf.PI * 2000f * t);
            
            samples[i] = (val1 * 0.5f + val2 * 0.3f + val3 * 0.2f) * envelope;
        }

        AudioClip clip = AudioClip.Create("Synth_Shine", sampleCount, 1, StandardSampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
    // 高音の2つの電子音を連続で鳴らし、時計のチャイム（時間追加の音）を生成します。
    public static AudioClip CreateChimeSound()
    {
        float duration = 0.25f;
        int sampleCount = (int)(StandardSampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / StandardSampleRate;
            float envelope = 1f - (t / duration);
            float freq = (t < 0.1f) ? 1200f : 1600f;
            float phase = 2f * Mathf.PI * freq * t;
            samples[i] = Mathf.Sin(phase) * envelope;
        }

        AudioClip clip = AudioClip.Create("Synth_Chime", sampleCount, 1, StandardSampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
    // ホワイトノイズに急激な指数関数的減衰をかけ、爆発音を生成します。
    public static AudioClip CreateExplosionSound()
    {
        float duration = 0.4f;
        int sampleCount = (int)(StandardSampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / StandardSampleRate;
            float envelope = Mathf.Exp(-8f * (t / duration));
            float noise = Random.value * 2f - 1f;
            samples[i] = noise * envelope;
        }

        AudioClip clip = AudioClip.Create("Synth_Explosion", sampleCount, 1, StandardSampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
    // 低周波の矩形波を減衰させ、ミスタップ時の警告ブザー音を生成します。
    public static AudioClip CreateBuzzerSound()
    {
        float duration = 0.25f;
        int sampleCount = (int)(StandardSampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / StandardSampleRate;
            float envelope = 1f - (t / duration);
            float val = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 120f * t));
            samples[i] = val * envelope * 0.4f;
        }

        AudioClip clip = AudioClip.Create("Synth_Buzzer", sampleCount, 1, StandardSampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
    // 高周波のノイズと鋭いアタック音を合成し、ガラスにヒビが入る「ピキッ」という音を生成します。
    public static AudioClip CreateCrackSound()
    {
        float duration = 0.1f;
        int sampleCount = (int)(StandardSampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / StandardSampleRate;
            float envelope = Mathf.Exp(-20f * t); // 急激に減衰
            
            // 高周波ノイズと少しのサイン波の混ざり
            float noise = Random.value * 2f - 1f;
            float tone = Mathf.Sin(2f * Mathf.PI * 4000f * t);
            
            samples[i] = (noise * 0.7f + tone * 0.3f) * envelope * 0.5f;
        }

        AudioClip clip = AudioClip.Create("Synth_Crack", sampleCount, 1, StandardSampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
    // レトロな電子音のメロディ（8音階のループ）を合成して、ゲーム中のBGMを生成します。
    public static AudioClip CreateBgmSound()
    {
        float duration = 4.0f;
        int sampleCount = (int)(BgmSampleRate * duration);
        float[] samples = new float[sampleCount];

        // メロディの周波数配列 (C4, D4, E4, F4, G4, F4, E4, D4)
        float[] melody = { 261.63f, 293.66f, 329.63f, 349.23f, 392.00f, 349.23f, 329.63f, 293.66f };

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / BgmSampleRate;
            int noteIndex = (int)(t / 0.5f) % melody.Length;
            float freq = melody[noteIndex];
            
            float phase = 2f * Mathf.PI * freq * t;
            float val = Mathf.Sin(phase);
            float noteTime = t % 0.5f;
            float envelope = Mathf.Exp(-4f * noteTime);
            
            samples[i] = val * envelope * 0.15f;
        }

        AudioClip clip = AudioClip.Create("Synth_BGM", sampleCount, 1, BgmSampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    // フューチャーファンク/エレクトロスウィング風の弾むビート、オクターブベース、コード進行を合成したBGMを生成します。
    public static AudioClip CreateFutureFunkBgm()
    {
        // 125 BPM (1拍 = 0.48秒, 1小節 = 1.92秒)
        float bpm = 125f;
        float beatDuration = 60f / bpm;
        float barDuration = beatDuration * 4f;
        float loopDuration = barDuration * 8f; // 8小節ループ (15.36秒)
        
        int sampleRate = BgmSampleRate;
        int sampleCount = (int)(sampleRate * loopDuration);
        float[] samples = new float[sampleCount];

        // 進行: Dm7 -> G7 -> Cmaj7 -> Am7 (ジャズ調コード)
        float[][] chords = new float[][] {
            new float[] { 146.83f, 174.61f, 220.00f, 261.63f }, // Dm7
            new float[] { 196.00f, 246.94f, 293.66f, 349.23f }, // G7
            new float[] { 130.81f, 164.81f, 196.00f, 246.94f }, // Cmaj7
            new float[] { 220.00f, 261.63f, 329.63f, 392.00f }, // Am7
            new float[] { 146.83f, 174.61f, 220.00f, 261.63f }, // Dm7
            new float[] { 196.00f, 246.94f, 293.66f, 349.23f }, // G7
            new float[] { 130.81f, 164.81f, 196.00f, 246.94f }, // Cmaj7
            new float[] { 220.00f, 277.18f, 329.63f, 392.00f }  // A7 (最後の解決)
        };

        // ベース用のルート音
        float[] rootNotes = new float[] { 73.42f, 98.00f, 65.41f, 55.00f, 73.42f, 98.00f, 65.41f, 55.00f };

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float barTime = t % barDuration;
            int barIndex = (int)(t / barDuration) % 8;

            // 1. ドラム - 4つ打ちキック
            float tBeat = t % beatDuration;
            float kick = Mathf.Sin(2f * Mathf.PI * 55f * tBeat - Mathf.Exp(-15f * tBeat) * 5f) * Mathf.Exp(-8f * tBeat);
            kick += (Random.value * 2f - 1f) * Mathf.Exp(-100f * tBeat) * 0.1f; // アタックノイズ

            // 2. ドラム - 2拍・4拍裏のスネア/クラップ
            float tSnare = (t + beatDuration) % (beatDuration * 2f);
            float snare = 0f;
            if (tSnare < 0.2f)
            {
                float noise = Random.value * 2f - 1f;
                snare = (noise * 0.8f + Mathf.Sin(2f * Mathf.PI * 250f * tSnare) * 0.2f) * Mathf.Exp(-12f * tSnare) * 0.5f;
            }

            // 3. ドラム - 裏拍ハイハット
            float tHat = (t + beatDuration / 2f) % beatDuration;
            float hat = 0f;
            if (tHat < 0.06f)
            {
                hat = (Random.value * 2f - 1f) * Mathf.Exp(-50f * tHat) * 0.12f;
            }

            // 4. ベースライン - シャッフル/スウィングの跳ねるオクターブ
            float tBass = tBeat % (beatDuration / 2f);
            int stepIndex = (int)(t / (beatDuration / 2f)) % 8;
            float baseFreq = rootNotes[barIndex];
            if (stepIndex % 2 != 0) baseFreq *= 2f; // 裏はオクターブ高音
            
            float phaseBass = 2f * Mathf.PI * baseFreq * t;
            // のこぎり波と三角波のブレンド
            float triBass = Mathf.Abs((phaseBass % (2f * Mathf.PI)) / Mathf.PI - 1f) * 2f - 1f;
            float bassVal = triBass * Mathf.Exp(-10f * tBass) * 0.35f;

            // 5. コードカッティング - シンセブラス（裏拍でのカッティング）
            int patternStep = (int)(barTime / (beatDuration / 4f)) % 16;
            float tChord = barTime % (beatDuration / 4f);
            float chordEnv = 0f;
            bool playChord = false;
            
            // 弾むカッティングのリズム
            if (patternStep == 2 || patternStep == 5 || patternStep == 8 || patternStep == 11 || patternStep == 14)
            {
                playChord = true;
                chordEnv = Mathf.Exp(-10f * tChord);
            }
            
            float chordVal = 0f;
            if (playChord)
            {
                float[] currentChord = chords[barIndex];
                foreach (float note in currentChord)
                {
                    float phaseNote = 2f * Mathf.PI * note * t;
                    float sawNote = 1f - (2f * (phaseNote % (2f * Mathf.PI)) / (2f * Mathf.PI));
                    chordVal += sawNote * 0.08f;
                }
                chordVal *= chordEnv;
            }

            // ミックス（音割れしないようにゲイン調整）
            samples[i] = (kick + snare + hat + bassVal + chordVal) * 0.25f;
        }

        AudioClip clip = AudioClip.Create("FutureFunk_BGM", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    // ゲームシーン用に、スプラトゥーンのサーモンラン（運鈍根）の極めて複雑な変拍子を完全に解析・再現したBGMを生成します。
    // 「10/8拍子から始まり、1小節ごとに拍数が1つずつ増え、最終的に25/8拍子に至る」という構造を完全再現。
    // 分子が4の倍数の時はリズムが綺麗にハマり、それ以外ははみ出すという特有の浮遊感を生み出します。
    public static AudioClip CreateSalmonRunStyleBgm()
    {
        // ベーステンポ 135 BPM (4分音符 = 0.444秒)
        float bpm = 135f;
        float quarterNoteDuration = 60f / bpm;
        float eighthNoteDuration = quarterNoteDuration / 2f; // 8分音符ベースで計算

        // 10/8 から 25/8 まで1ずつ増える小節ごとの8分音符数に加え、最後にループを繋ぐための「締めの16/8拍子（4/4拍子×2）」を追加
        int[] eighthsPerBar = new int[] { 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 16 };
        int totalEighths = 0;
        foreach (int b in eighthsPerBar) totalEighths += b; // 合計296 (8分音符)

        float loopDuration = totalEighths * eighthNoteDuration; // 約65.7秒
        
        int sampleRate = BgmSampleRate;
        int sampleCount = (int)(sampleRate * loopDuration);
        float[] samples = new float[sampleCount];

        // キャッチーだがどこか不安を煽る進行: Am -> F -> C -> G を繰り返す
        float[][] chords = new float[][] {
            new float[] { 220.00f, 261.63f, 329.63f }, // Am
            new float[] { 174.61f, 220.00f, 261.63f }, // F
            new float[] { 130.81f, 164.81f, 196.00f }, // C
            new float[] { 196.00f, 246.94f, 293.66f }  // G
        };

        float[] rootNotes = new float[] { 55.00f, 43.65f, 65.41f, 49.00f }; // A1, F1, C2, G1
        // メロディ用の音階（Aマイナーペンタトニック＋不協和音ブルーノート）
        float[] melodyScale = new float[] { 440.00f, 493.88f, 523.25f, 587.33f, 611.00f, 659.25f, 783.99f };

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            
            // 全体の8分音符の進行位置 (0 〜 296)
            float p = (t / eighthNoteDuration) % totalEighths;
            int stepIndex = (int)p; // 現在の全体8分音符インデックス
            float stepTime = p % 1.0f; // 現在の8分音符内の進行度(0〜1)

            // 現在の8分音符が、どの小節(barIndex)の何拍目(barStepIndex)かを計算
            int tempEighths = stepIndex;
            int barIndex = 0;
            int barStepIndex = 0;
            for (int b = 0; b < eighthsPerBar.Length; b++)
            {
                if (tempEighths < eighthsPerBar[b])
                {
                    barIndex = b;
                    barStepIndex = tempEighths;
                    break;
                }
                tempEighths -= eighthsPerBar[b];
            }

            int currentBarEighths = eighthsPerBar[barIndex];
            int chordIndex = barIndex % chords.Length; // 4コードのループ

            // 1. ドラム - 4つの8分音符（2拍）を1グループとする
            // barStepIndex % 4 == 0 がキック、2 がスネア。
            // 小節の頭(barStepIndex == 0)は強制的にキックを鳴らすことで、中途半端な長さの小節でつまずく感覚を作る
            
            // キックのタイミング計算
            int lastKickStep = barStepIndex - (barStepIndex % 4);
            if (barStepIndex == 0) lastKickStep = 0;
            float tKick = ((barStepIndex - lastKickStep) + stepTime) * eighthNoteDuration;
            
            float kick = 0f;
            if (tKick < 0.4f)
            {
                kick = Mathf.Sin(2f * Mathf.PI * 60f * tKick - Mathf.Exp(-18f * tKick) * 6f) * Mathf.Exp(-8f * tKick);
                kick += (Random.value * 2f - 1f) * Mathf.Exp(-120f * tKick) * 0.12f;
            }

            // スネアのタイミング計算
            int lastSnareStep = -1;
            if (barStepIndex >= 2)
            {
                // 直近のスネアは、直近の4の倍数+2のインデックス
                lastSnareStep = barStepIndex - ((barStepIndex - 2) % 4);
            }
            
            float snare = 0f;
            if (lastSnareStep >= 0 && barStepIndex != 0) // 小節の頭は強制キックなのでスネアは鳴らさない
            {
                float tSnare = ((barStepIndex - lastSnareStep) + stepTime) * eighthNoteDuration;
                if (tSnare < 0.18f)
                {
                    float noise = Random.value * 2f - 1f;
                    snare = (noise * 0.7f + Mathf.Sin(2f * Mathf.PI * 220f * tSnareToUse(tSnare)) * 0.3f) * Mathf.Exp(-14f * tSnare) * 0.4f;
                }
            }

            // 3. ドラム - 裏拍ハイハット (16分裏＝8分音符の後半)
            float hat = 0f;
            if (stepTime >= 0.5f)
            {
                float tHat = (stepTime - 0.5f) * eighthNoteDuration;
                if (tHat < 0.05f)
                {
                    hat = (Random.value * 2f - 1f) * Mathf.Exp(-60f * tHat) * 0.1f;
                }
            }

            // 4. ベース - 8分音符で刻む跳ねるシンセベース
            float tBass = stepTime * eighthNoteDuration;
            float baseFreq = rootNotes[chordIndex];
            
            // 裏拍（奇数）のときはオクターブ上にジャンプしてスウィング感を出す。小節ごとにリセットし不気味さを強調。
            if (barStepIndex % 2 != 0) baseFreq *= 2f;
            
            float phaseBass = 2f * Mathf.PI * baseFreq * t;
            float sawBass = 1f - (2f * (phaseBass % (2f * Mathf.PI)) / (2f * Mathf.PI));
            float triBass = Mathf.Abs((phaseBass % (2f * Mathf.PI)) / Mathf.PI - 1f) * 2f - 1f;
            float bassVal = (sawBass * 0.7f + triBass * 0.3f) * Mathf.Exp(-10f * tBass) * 0.35f;

            // 5. メロディ - 16分音符でウネるピコピコシンセアルペジオ
            float t16th = (stepTime % 0.5f) * eighthNoteDuration;
            int melodyStep = stepIndex * 2 + (stepTime >= 0.5f ? 1 : 0); // 全体の16分音符インデックス
            
            // 17音の奇数パターンをループ（ポリメーター）
            int[] notePattern = new int[] { 0, 2, 4, 3, 1, 6, 2, 4, 0, 5, 2, 6, 4, 1, 3, 2, 5 };
            float noteFreq = melodyScale[notePattern[melodyStep % notePattern.Length] % melodyScale.Length];
            
            // Gコードでは少し盛り上がるように音程をシフト
            if (chordIndex == 3) noteFreq *= 1.2f;

            float phaseMelody = 2f * Mathf.PI * noteFreq * t;
            float pulseMelody = Mathf.Sin(phaseMelody) > 0f ? 0.3f : -0.3f;
            float melodyEnv = Mathf.Exp(-15f * t16th);
            float melodyVal = pulseMelody * melodyEnv * 0.18f;

            // 6. コード - 背景のシンセパッド
            float chordVal = 0f;
            float[] currentChord = chords[chordIndex];
            foreach (float note in currentChord)
            {
                chordVal += Mathf.Sin(2f * Mathf.PI * note * 2f * t) * 0.05f;
            }
            // 4つの8分音符（2拍）ごとにパルスさせてリズムの土台を作る
            float pulseTime = (barStepIndex % 4) * eighthNoteDuration + stepTime * eighthNoteDuration;
            float padEnv = 0.4f + 0.6f * Mathf.Exp(-1.2f * pulseTime);
            chordVal *= padEnv;

            // 7. 締めのフィルインとスイープ（最後の小節）
            float sweep = 0f;
            if (barIndex == eighthsPerBar.Length - 1)
            {
                float barProgress = ((float)barStepIndex + stepTime) / currentBarEighths;
                float noise = Random.value * 2f - 1f;
                // 次のループ頭に向けて盛り上がるノイズスイープ
                sweep = noise * Mathf.Pow(barProgress, 2f) * 0.25f;

                // 最後の8分音符8つ分(barStepIndex >= 8)でスネア連打（ドラムフィル）
                if (barStepIndex >= 8)
                {
                    float tFill = stepTime * eighthNoteDuration;
                    if (tFill < 0.15f)
                    {
                        snare += (noise * 0.7f + Mathf.Sin(2f * Mathf.PI * 220f * tSnareToUse(tFill)) * 0.3f) * Mathf.Exp(-20f * tFill) * 0.4f * barProgress;
                    }
                }
            }

            // 8. ループ頭のクラッシュシンバル（切り替わりの違和感を消すためのドロップ演出）
            float crash = 0f;
            float tCrash = p * eighthNoteDuration; // ループ開始からの経過時間
            if (tCrash < 2.0f) // 最初の2秒間だけ鳴らす
            {
                float noise = Random.value * 2f - 1f;
                crash = noise * Mathf.Exp(-1.5f * tCrash) * 0.4f;
            }

            // ミックス
            samples[i] = (kick + snare + hat + bassVal + melodyVal + chordVal + sweep + crash) * 0.22f;
        }

        AudioClip clip = AudioClip.Create("ChiptuneUndonkon_BGM", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    // リザルト画面用に、プレイ後の達成感を高める明るく爽快な「ハッピー・フューチャーポップ」風BGM（4小節ループ）を生成します。
    // 哀愁感をなくし、ポジティブにテンションが上がるポップな曲調です。
    public static AudioClip CreateLoFiBgm()
    {
        // 120 BPM (1拍 = 0.5秒, 4小節ループ = 8.0秒)
        float bpm = 120f;
        float beatDuration = 60f / bpm;
        float barDuration = beatDuration * 4f;
        float loopDuration = barDuration * 4f; // 8.0秒
        
        int sampleRate = BgmSampleRate;
        int sampleCount = (int)(sampleRate * loopDuration);
        float[] samples = new float[sampleCount];

        // 前向きでハッピーなコード進行: Fmaj7 -> G -> Em7 -> Am7
        float[][] chords = new float[][] {
            new float[] { 174.61f, 220.00f, 261.63f, 329.63f }, // Fmaj7 (F, A, C, E)
            new float[] { 196.00f, 246.94f, 293.66f, 392.00f }, // G (G, B, D, G)
            new float[] { 164.81f, 196.00f, 246.94f, 293.66f }, // Em7 (E, G, B, D)
            new float[] { 220.00f, 261.63f, 329.63f, 392.00f }  // Am7 (A, C, E, G)
        };

        // ベースのルート音
        float[] rootNotes = new float[] { 43.65f, 49.00f, 41.20f, 55.00f }; // F1, G1, E1, A1

        // 明るいメロディ用の音階（Cメジャースケール）
        float[] melodyScale = new float[] { 523.25f, 587.33f, 659.25f, 698.46f, 783.99f, 880.00f, 987.77f }; // C5, D5, E5, F5, G5, A5, B5

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float barTime = t % barDuration;
            int barIndex = (int)(t / barDuration) % 4;

            // 1. ドラム - 軽快な4つ打ちキック
            float tBeat = t % beatDuration;
            float kick = Mathf.Sin(2f * Mathf.PI * 55f * tBeat - Mathf.Exp(-16f * tBeat) * 5f) * Mathf.Exp(-8f * tBeat);
            kick += (Random.value * 2f - 1f) * Mathf.Exp(-100f * tBeat) * 0.1f;

            // 2. ドラム - 2拍・4拍の明るいハンドクラップ/スネア
            float tSnare = (t + beatDuration) % (beatDuration * 2f);
            float snare = 0f;
            if (tSnare < 0.15f)
            {
                float noise = Random.value * 2f - 1f;
                // 明るい高音寄りのクラップ音
                snare = (noise * 0.75f + Mathf.Sin(2f * Mathf.PI * 350f * tSnare) * 0.25f) * Mathf.Exp(-16f * tSnare) * 0.35f;
            }

            // 3. ドラム - 裏拍でハネる軽快なオープンハイハット
            float tHat = (t + beatDuration / 2f) % beatDuration;
            float hat = 0f;
            if (tHat < 0.08f)
            {
                hat = (Random.value * 2f - 1f) * Mathf.Exp(-35f * tHat) * 0.12f;
            }

            // 4. ベース - 軽やかに動くディスコベース
            float tBass = tBeat % (beatDuration / 2f);
            int stepIndex = (int)(t / (beatDuration / 2f)) % 8;
            float baseFreq = rootNotes[barIndex];
            
            // ベースフレーズの動き
            if (stepIndex == 2 || stepIndex == 3 || stepIndex == 6 || stepIndex == 7)
            {
                baseFreq *= 1.5f; // 5度上へジャンプしてノリを作る
            }
            else if (stepIndex % 2 != 0)
            {
                baseFreq *= 2f; // オクターブジャンプ
            }

            float phaseBass = 2f * Mathf.PI * baseFreq * t;
            float triBass = Mathf.Abs((phaseBass % (2f * Mathf.PI)) / Mathf.PI - 1f) * 2f - 1f;
            float bassVal = triBass * Mathf.Exp(-12f * tBass) * 0.35f;

            // 5. メロディ - 16分音符のキラキラした上昇アルペジオ
            float tStep = t % (beatDuration / 4f);
            int melodyStep = (int)(t / (beatDuration / 4f)) % 16;
            
            // 明るく駆け上がるようなパターン
            int[] notePattern = new int[] { 0, 2, 4, 6, 7, 5, 4, 2, 0, 3, 5, 7, 6, 4, 2, 0 };
            float noteFreq = melodyScale[notePattern[melodyStep] % melodyScale.Length];

            float phaseMelody = 2f * Mathf.PI * noteFreq * t;
            // 澄んだ三角波で綺麗なピコピコ感を作る
            float triMelody = Mathf.Abs((phaseMelody % (2f * Mathf.PI)) / Mathf.PI - 1f) * 2f - 1f;
            float melodyEnv = Mathf.Exp(-18f * tStep);
            float melodyVal = triMelody * melodyEnv * 0.15f;

            // 6. コード - 空間を広げるさわやかなシンセパッド
            float chordVal = 0f;
            float[] currentChord = chords[barIndex];
            foreach (float note in currentChord)
            {
                chordVal += Mathf.Sin(2f * Mathf.PI * note * t) * 0.04f;
            }
            float padEnv = 0.5f + 0.5f * Mathf.Exp(-1.2f * barTime);
            chordVal *= padEnv;

            // ミックス
            samples[i] = (kick + snare + hat + bassVal + melodyVal + chordVal) * 0.22f;
        }

        AudioClip clip = AudioClip.Create("FuturePopBgm_Result", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    // スネア用のローカルヘルパー（インラインでのみ使用）
    private static float tSnareToUse(float t)
    {
        return t;
    }
    // ゲーム終了時に鳴らす「タイムアップ（ゲーム終了）」用の専用ジングル
    public static AudioClip CreateTimeUpJingle()
    {
        int sampleRate = BgmSampleRate;
        float duration = 2.5f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            
            // 1. ピピピーッという焦燥感を煽るホイッスル音
            float whistleFreq = 1200f + Mathf.Sin(t * 40f) * 50f;
            float whistleEnv = 0f;
            if (t < 0.08f) whistleEnv = 1f;
            else if (t > 0.16f && t < 0.24f) whistleEnv = 1f;
            else if (t > 0.32f) whistleEnv = Mathf.Exp(-3f * (t - 0.32f));
            float whistle = Mathf.Sin(2f * Mathf.PI * whistleFreq * t) * whistleEnv * 0.25f;

            // 2. ズドーンと落ちるベースドロップ（曲が強制終了したような感覚）
            float dropFreq = 300f * Mathf.Exp(-5f * t);
            float dropEnv = Mathf.Exp(-1.5f * t);
            float drop = Mathf.Sin(2f * Mathf.PI * dropFreq * t) * dropEnv * 0.4f;

            // 3. 不協和音のクラッシュ（カオスな変拍子の終焉を飾る不穏な和音）
            float cluster = 0f;
            cluster += Mathf.Sin(2f * Mathf.PI * 440.00f * t);
            cluster += Mathf.Sin(2f * Mathf.PI * 466.16f * t); // m2
            cluster += Mathf.Sin(2f * Mathf.PI * 523.25f * t); // m3
            cluster += Mathf.Sin(2f * Mathf.PI * 587.33f * t); // 4
            cluster += Mathf.Sin(2f * Mathf.PI * 622.25f * t); // b5
            // 時間経過でピッチが歪んでいく
            float distort = Mathf.Exp(-2f * t);
            cluster *= distort * 0.06f;

            // 4. シュワワ…と消えていくノイズ
            float noise = (Random.value * 2f - 1f) * Mathf.Exp(-2f * t) * 0.1f;

            samples[i] = whistle + drop + cluster + noise;
        }

        AudioClip clip = AudioClip.Create("TimeUpJingle", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
