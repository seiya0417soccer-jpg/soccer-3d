using UnityEditor;
using UnityEngine;

/// <summary>
/// ゲーム開発支援ウィンドウ
///
/// ゲーム開発時に使用する各種設定と、開発支援機能の
/// 利用方法をUnity Editor上の一つのウィンドウに集約する。
///
/// 【主な機能】
/// ・勇者、バトル、敵、カメラ、パズルの各種設定を表示・編集
/// ・Jev自動プレイ機能の設定を表示
/// ・Jev自動プレイ機能の操作方法を説明
///
/// 【設計方針】
/// ・既存のScriptableObjectをそのまま利用する。
/// ・既存のゲーム内処理には変更を加えない。
/// ・Jevの既存UIやJキーによる操作方法も変更しない。
/// ・開発時に必要な設定や情報を一か所から確認できるようにする。
/// </summary>
public class GameDevelopmentSupportWindow : EditorWindow
{
    // =========================================================
    // スクロール管理
    // =========================================================

    /// <summary>
    /// ウィンドウ内のスクロール位置を保持する。
    /// 設定項目が画面に収まらない場合に使用する。
    /// </summary>
    private Vector2 _scrollPosition;


    // =========================================================
    // ScriptableObjectの参照
    // =========================================================

    /// <summary>
    /// ゲーム内で使用している設定アセットへの参照。
    ///
    /// 新しい設定アセットを作るのではなく、
    /// Assets/SOに存在する既存のアセットを検索して取得する。
    /// </summary>
    private YushaSettingSO _yushaSettings;
    private BattleSettingSO _battleSettings;
    private EnemySettingSO _enemySettings;
    private CameraSettingSO _cameraSettings;
    private PuzzleFieldSO _puzzleSettings;
    private JevAutoPlaySettingsSO _jevSettings;


    // =========================================================
    // 各設定セクションの表示状態
    // =========================================================

    /// <summary>
    /// 各設定項目を折りたたんで表示できるようにする。
    /// 初期状態ではすべて展開しておく。
    /// </summary>
    private bool _showYushaSettings = true;
    private bool _showBattleSettings = true;
    private bool _showEnemySettings = true;
    private bool _showCameraSettings = true;
    private bool _showPuzzleSettings = true;
    private bool _showJevSettings = true;


    // =========================================================
    // ウィンドウの起動処理
    // =========================================================

    /// <summary>
    /// Unity Editor上部のメニューからウィンドウを開く。
    ///
    /// Tools → ゲーム開発支援
    /// から起動できる。
    /// </summary>
    [MenuItem("Tools/ゲーム開発支援")]
    private static void OpenWindow()
    {
        GameDevelopmentSupportWindow window =
            GetWindow<GameDevelopmentSupportWindow>();

        window.titleContent = new GUIContent("ゲーム開発支援");

        // ウィンドウの最小サイズを設定する。
        window.minSize = new Vector2(620, 550);

        window.Show();
    }


    /// <summary>
    /// ウィンドウが有効になったときに実行される。
    /// 最初に既存の設定アセットを取得する。
    /// </summary>
    private void OnEnable()
    {
        RefreshSettings();
    }


    // =========================================================
    // ScriptableObjectの検索・取得
    // =========================================================

    /// <summary>
    /// Assets/SOフォルダから各種設定アセットを取得する。
    ///
    /// 既存のScriptableObjectをそのまま参照するため、
    /// SOのクラス構造やゲーム側の処理を変更する必要はない。
    ///
    /// アセットを追加・変更した場合は、
    /// 更新ボタンから再取得できる。
    /// </summary>
    private void RefreshSettings()
    {
        _yushaSettings = FindAsset<YushaSettingSO>();

        _battleSettings = FindAsset<BattleSettingSO>();

        _enemySettings = FindAsset<EnemySettingSO>();

        _cameraSettings = FindAsset<CameraSettingSO>();

        _puzzleSettings = FindAsset<PuzzleFieldSO>();

        _jevSettings = FindAsset<JevAutoPlaySettingsSO>();
    }


    /// <summary>
    /// 指定された型のScriptableObjectを検索する共通処理。
    ///
    /// 型ごとに検索処理を作るのではなく、
    /// ジェネリックメソッドにすることで検索処理を共通化している。
    ///
    /// Tには取得したいScriptableObjectの型が入る。
    /// </summary>
    private static T FindAsset<T>() where T : ScriptableObject
    {
        // Assets/SOの中から指定した型のアセットを検索する。
        string[] guids = AssetDatabase.FindAssets(
            $"t:{typeof(T).Name}",
            new[] { "Assets/SO" }
        );

        // 検索結果から実際のアセットを取得する。
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            T asset = AssetDatabase.LoadAssetAtPath<T>(path);

            // 正しく取得できた場合は、そのアセットを返す。
            if (asset != null)
            {
                return asset;
            }
        }

        // 見つからなかった場合はnullを返す。
        return null;
    }


    // =========================================================
    // 画面全体の描画処理
    // =========================================================

    /// <summary>
    /// Unity EditorのGUI描画処理。
    ///
    /// ウィンドウが表示されている間、Unityから呼び出される。
    ///
    /// 各設定セクションの描画処理を呼び出し、
    /// 画面全体の構成を管理する。
    /// </summary>
    private void OnGUI()
    {
        // 日本語の長い設定名も見やすくなるように、
        // ラベル部分の表示幅をウィンドウサイズに合わせて調整する。
        float previousLabelWidth = EditorGUIUtility.labelWidth;

        EditorGUIUtility.labelWidth = Mathf.Clamp(
            position.width * 0.43f,
            200f,
            310f
        );


        // -----------------------------------------
        // タイトルと概要
        // -----------------------------------------

        EditorGUILayout.Space(10);

        EditorGUILayout.LabelField(
            "ゲーム開発支援ツール",
            EditorStyles.largeLabel
        );

        EditorGUILayout.Space(5);

        EditorGUILayout.HelpBox(
            "このウィンドウでは、ゲーム内で使用する各種設定と、" +
            "開発支援機能の利用方法をまとめて確認できます。\n\n" +
            "ScriptableObjectによるパラメーターの確認・編集や、" +
            "Jev自動プレイ機能の操作方法を一か所に集約しています。",
            MessageType.Info
        );


        // -----------------------------------------
        // 設定アセットの再取得
        // -----------------------------------------

        EditorGUILayout.Space(5);

        if (GUILayout.Button("設定アセットを再取得"))
        {
            RefreshSettings();
        }

        EditorGUILayout.Space(10);


        // -----------------------------------------
        // スクロール領域
        // -----------------------------------------

        // 画面内に収まらない設定項目をスクロールできるようにする。
        _scrollPosition = EditorGUILayout.BeginScrollView(
            _scrollPosition
        );


        // =================================================
        // 1. 勇者の設定
        // =================================================

        DrawSettingsSection(
            "勇者の設定",
            "勇者の移動速度や攻撃に関するパラメーターを管理します。\n" +
            "YushaBrainから参照される設定です。",
            _yushaSettings,
            ref _showYushaSettings
        );


        // =================================================
        // 2. バトルの設定
        // =================================================

        DrawSettingsSection(
            "バトルの設定",
            "パズルの消去によって発生するバフ・デバフの設定を管理します。\n" +
            "BattleMainManagerから参照される設定です。",
            _battleSettings,
            ref _showBattleSettings
        );


        // =================================================
        // 3. 敵の設定
        // =================================================

        DrawSettingsSection(
            "敵の設定",
            "敵の最大出現数やスポーン範囲を管理します。\n" +
            "EnemySpawnerから参照される設定です。",
            _enemySettings,
            ref _showEnemySettings
        );


        // =================================================
        // 4. カメラの設定
        // =================================================

        DrawSettingsSection(
            "カメラの設定",
            "ゲーム画面のカメラサイズや配置に関する設定です。",
            _cameraSettings,
            ref _showCameraSettings
        );


        // =================================================
        // 5. パズルフィールドの設定
        // =================================================

        DrawSettingsSection(
            "パズルフィールドの設定",
            "パズルの盤面サイズを管理します。\n" +
            "横幅と高さの設定を確認できます。",
            _puzzleSettings,
            ref _showPuzzleSettings
        );


        // =================================================
        // 6. Jev自動プレイの設定
        // =================================================

        DrawSettingsSection(
            "Jev自動プレイの設定",
            "Jevによる自動プレイで使用する専用の設定です。",
            _jevSettings,
            ref _showJevSettings
        );


        // =================================================
        // 7. Jev自動プレイの利用方法
        // =================================================

        DrawJevUsage();


        // =================================================
        // 8. ツールについて
        // =================================================

        DrawAboutSection();


        EditorGUILayout.EndScrollView();


        // 他のUnity Editorの表示に影響しないように、
        // 変更前のラベル幅に戻す。
        EditorGUIUtility.labelWidth = previousLabelWidth;
    }


    // =========================================================
    // ScriptableObjectの設定項目を描画する共通処理
    // =========================================================

    /// <summary>
    /// 指定されたScriptableObjectの設定項目を画面に表示する。
    ///
    /// SerializedObjectとSerializedPropertyを使用することで、
    /// 既存のScriptableObjectにあるprivateフィールドも
    /// クラス側を変更せずに表示・編集できる。
    ///
    /// また、フィールド名に対応した日本語の表示名と説明を
    /// 設定することで、利用者が内容を理解しやすくする。
    /// </summary>
    private void DrawSettingsSection<T>(
        string sectionName,
        string description,
        T settings,
        ref bool isExpanded
    ) where T : ScriptableObject
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);


        // -----------------------------------------
        // セクション名
        // -----------------------------------------

        // クリックすると設定項目を開閉できる。
        isExpanded = EditorGUILayout.Foldout(
            isExpanded,
            sectionName,
            true
        );


        if (isExpanded)
        {
            EditorGUILayout.Space(3);

            // 設定項目の用途を表示する。
            EditorGUILayout.LabelField(
                description,
                EditorStyles.wordWrappedLabel
            );

            EditorGUILayout.Space(5);


            // -----------------------------------------
            // アセットが見つからなかった場合
            // -----------------------------------------

            if (settings == null)
            {
                EditorGUILayout.HelpBox(
                    $"{typeof(T).Name} が見つかりません。\n" +
                    "Assets/SOフォルダに設定アセットが存在するか確認してください。",
                    MessageType.Warning
                );
            }
            else
            {
                // 現在参照している設定アセットを表示する。
                // ここでは別のアセットへの変更はできないようにする。
                EditorGUI.BeginDisabledGroup(true);

                EditorGUILayout.ObjectField(
                    "設定アセット",
                    settings,
                    typeof(T),
                    false
                );

                EditorGUI.EndDisabledGroup();


                // -----------------------------------------
                // 設定値の表示・編集
                // -----------------------------------------

                // SerializedObjectを通して設定アセットを操作する。
                SerializedObject serializedObject =
                    new SerializedObject(settings);

                // 現在のアセットの情報を読み込む。
                serializedObject.Update();

                // アセット内に保存されているフィールドを取得する。
                SerializedProperty property =
                    serializedObject.GetIterator();

                // 最初の階層から順番に取得する。
                bool enterChildren = true;

                while (property.NextVisible(enterChildren))
                {
                    // 子階層の処理はPropertyField側に任せる。
                    enterChildren = false;

                    // ScriptableObject自身のスクリプト参照は表示しない。
                    if (property.propertyPath == "m_Script")
                    {
                        continue;
                    }

                    // フィールド名に対応した日本語の名前と説明を取得する。
                    GUIContent japaneseLabel =
                        GetJapaneseLabel(settings, property);

                    // 日本語の名前と説明で設定項目を表示する。
                    EditorGUILayout.PropertyField(
                        property,
                        japaneseLabel,
                        true
                    );
                }

                // 編集された内容を元の設定アセットに反映する。
                serializedObject.ApplyModifiedProperties();
            }
        }

        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(5);
    }


    // =========================================================
    // 設定項目の日本語表示名・説明
    // =========================================================

    /// <summary>
    /// ScriptableObjectの種類とフィールド名に応じて、
    /// 日本語の表示名と説明を返す。
    ///
    /// 既存のSO内の変数名は変更せず、
    /// EditorWindow上での表示だけを日本語にする。
    ///
    /// GUIContentの第1引数は表示名、
    /// 第2引数はマウスを合わせたときに表示される説明。
    /// </summary>
    private static GUIContent GetJapaneseLabel(
        ScriptableObject settings,
        SerializedProperty property)
    {
        string typeName = settings.GetType().Name;

        string propertyName = property.propertyPath;

        switch (typeName)
        {
            // =====================================
            // 勇者の設定
            // =====================================

            case nameof(YushaSettingSO):

                switch (propertyName)
                {
                    case "_defaultSpeed":
                        return new GUIContent(
                            "基本移動速度",
                            "勇者が通常時に移動する速度です。"
                        );

                    case "_attackDistance":
                        return new GUIContent(
                            "攻撃距離",
                            "勇者が敵を攻撃する距離です。"
                        );

                    case "_attackDelay":
                        return new GUIContent(
                            "攻撃モーション後の待機時間",
                            "攻撃モーション後、敵を破壊するまでの待機時間です。"
                        );
                }

                break;


            // =====================================
            // バトルの設定
            // =====================================

            case nameof(BattleSettingSO):

                switch (propertyName)
                {
                    case "_secondsPerBlock":
                        return new GUIContent(
                            "ブロック1個あたりのバフ持続時間",
                            "消去したブロック1個あたりに加算されるバフの持続時間です。"
                        );

                    case "_speedPerBlock":
                        return new GUIContent(
                            "ブロック1個あたりの速度上昇量",
                            "消去したブロック数に応じて加算される速度上昇量です。"
                        );

                    case "_eKeyDebuffDuration":
                        return new GUIContent(
                            "Eキー爆弾のデバフ持続時間",
                            "Eキー爆弾によって発生するデバフの持続時間です。"
                        );
                }

                break;


            // =====================================
            // 敵の設定
            // =====================================

            case nameof(EnemySettingSO):

                switch (propertyName)
                {
                    case "_maxEnemies":
                        return new GUIContent(
                            "同時に存在する敵の最大数",
                            "ゲーム内に同時に存在できる敵の最大数です。"
                        );

                    case "_spawnRange":
                        return new GUIContent(
                            "敵のスポーン範囲",
                            "敵が出現する範囲を設定します。"
                        );
                }

                break;


            // =====================================
            // カメラの設定
            // =====================================

            case nameof(CameraSettingSO):

                switch (propertyName)
                {
                    case "orthographicSize":
                        return new GUIContent(
                            "カメラの表示範囲",
                            "カメラの表示範囲を調整します。"
                        );

                    case "cameraZ":
                        return new GUIContent(
                            "カメラのZ座標",
                            "カメラの奥行き方向の位置を設定します。"
                        );
                }

                break;


            // =====================================
            // パズルフィールドの設定
            // =====================================

            case nameof(PuzzleFieldSO):

                switch (propertyName)
                {
                    case "hight":
                        return new GUIContent(
                            "盤面の高さ",
                            "パズルフィールドの縦方向のマス数です。"
                        );

                    case "wide":
                        return new GUIContent(
                            "盤面の横幅",
                            "パズルフィールドの横方向のマス数です。"
                        );
                }

                break;


            // =====================================
            // Jev自動プレイの設定
            // =====================================

            case nameof(JevAutoPlaySettingsSO):

                switch (propertyName)
                {
                    case "fallStepInterval":
                        return new GUIContent(
                            "1マス落下するまでの秒数",
                            "Jev自動プレイ時に、ブロックが1マス落下するまでの時間です。"
                        );
                }

                break;
        }


        // 対応する表示名がない場合は、
        // Unity標準の表示名と説明を使用する。
        return new GUIContent(
            property.displayName,
            property.tooltip
        );
    }


    // =========================================================
    // Jev自動プレイの利用方法
    // =========================================================

    /// <summary>
    /// 既存のJev自動プレイ機能の操作方法を表示する。
    ///
    /// 今回は既存のゲーム内UIやJキーの処理を変更せず、
    /// 利用者が操作方法を確認できるように説明をまとめる。
    /// </summary>
    private void DrawJevUsage()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);


        EditorGUILayout.LabelField(
            "Jev自動プレイの利用方法",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space(5);

        EditorGUILayout.HelpBox(
            "Jevは、ゲーム内のパズルを自動で操作するための開発支援機能です。\n" +
            "以下の手順で既存のJev機能を利用できます。",
            MessageType.Info
        );


        // 操作手順を番号付きで表示する。

        EditorGUILayout.LabelField(
            "① ゲームをPlay Modeで起動します。"
        );

        EditorGUILayout.LabelField(
            "② ゲーム画面にあるJevタブを選択します。"
        );

        EditorGUILayout.LabelField(
            "③ Jevタブを選択した状態でJキーを押します。"
        );

        EditorGUILayout.LabelField(
            "④ Jevとの通信が開始され、自動プレイの判断を行います。"
        );


        EditorGUILayout.Space(5);

        EditorGUILayout.HelpBox(
            "※Jevの既存UIや操作方法は変更していません。\n" +
            "このウィンドウでは利用方法の説明のみを行っています。",
            MessageType.None
        );


        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(5);
    }


    // =========================================================
    // ツールについて
    // =========================================================

    /// <summary>
    /// このツール自体の目的と設計方針を表示する。
    ///
    /// 利用者が、このウィンドウで何を管理できるのかを
    /// 確認できるようにする。
    /// </summary>
    private void DrawAboutSection()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);


        EditorGUILayout.LabelField(
            "このツールについて",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField(
            "このウィンドウは、ゲーム開発時に使用する設定や" +
            "開発支援機能へのアクセスを整理することを目的としています。",
            EditorStyles.wordWrappedLabel
        );

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField(
            "【主な目的】",
            EditorStyles.boldLabel
        );

        EditorGUILayout.LabelField(
            "・各種ScriptableObjectの設定を一か所から確認・編集する。\n" +
            "・Jev自動プレイ機能の利用方法を確認できるようにする。\n" +
            "・開発時に必要な設定や情報を探しやすくする。",
            EditorStyles.wordWrappedLabel
        );

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField(
            "【設計方針】",
            EditorStyles.boldLabel
        );

        EditorGUILayout.LabelField(
            "既存のゲーム内処理や設定アセットの構造を維持し、" +
            "開発時の操作・確認を行うための窓口を追加しています。",
            EditorStyles.wordWrappedLabel
        );


        EditorGUILayout.EndVertical();
    }
}