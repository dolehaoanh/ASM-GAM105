using UnityEngine;


namespace SingletonExample
{
    //VI DU 1: SINGLETON KO KE THUA MONOBEHAVIOUR (KO HIEN TRONG EDITOR)
    // public class ScoreKeeper
    // {
    //     static ScoreKeeper instance;
    //     // Dong nay la neu ko tim thay instance (??=) thi public static property Instance se khoi tao mot instance moi:
    //     public static ScoreKeeper Instance => instance ??= new ScoreKeeper();
    // }


    //VI DU 2: SINGLETON KE THUA MONOBEHAVIOUR (EXPOSED TO EDITOR)
    // public class ScoreKeeper : MonoBehaviour
    // {
    //     public static ScoreKeeper Instance { get; private set; }
    //     public int Score { get; private set; }
    //     void Awake()
    //     {
    //         if (Instance == nulÂl)
    //         {
    //             Instance = this;
    //         }
    //         else
    //         {
    //             Destroy(gameObject);
    //         }
    //     }

    //     public void AddScore(int score)
    //     {
    // Score += score;
    //     }
    // }


    public class Singleton<T> : MonoBehaviour where T : Component
    {
        protected static T instance;

        public static bool HasInstance => instance != null;
        public static T TryGetInstance() => HasInstance ? instance : null;


        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<T>();
                    if (instance == null)
                    {
                        var go = new GameObject(typeof(T).Name + "Auto-Generated");
                        instance = go.AddComponent<T>();
                    }
                }
                return instance;
            }
        }

        protected virtual void Awake()
        {
            InitializeSingleton();
        }

        protected virtual void InitializeSingleton()
        {
            if (!Application.isPlaying) return;
            instance = this as T;
        }
    }
}

