using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class TestAITraining : MonoBehaviour
{
    // UI elements
    public Button trainButton; //test
    public Button testButtion; //train
    public TextMeshProUGUI infoText; // hien thi thong tin train
    public TextMeshProUGUI consoleText; // hien thi qua console

    // Khai bao cac bien AI
    private int agentPos = 0; // Vi tri AI hien tai (0-3
    private int goalPos = 3; // Vi tri muc tieu AI (0-3)
    private int steps = 0; // so buoc da di
    private int maxSteps = 10; // so buoc toi da

    //AI Brain (Q-Table hoac Neural Network) - luu tru "kinh nghiem" cua AI: "vi tri A , hanh dong AI => ... "

    private System.Collections.Generic.Dictionary<string, float> aibrain = new System.Collections.Generic.Dictionary<string, float>();
    // -- cai daat phan training

    private bool isTraining = false; // Dang training hay khong
    private int trainingCount = 0; // So lan training da thuc hien
    private int successCount = 0; // So lan training thanh cong 
    void Start()
    {
        // -- khoi tao game
        Debug.Log("AI Training started");
        UpdateUI();
        UpdateConsole("AI Training Game Ready,\nClick 'Train' to start training.");
        //gan nut bam
        if (trainButton != null) trainButton.onClick.AddListener(StartTraining);
        if (testButtion != null) testButtion.onClick.AddListener(TestAI);

    }
    void Update()
    {
        // --- Chay training moi Frame
        if (isTraining)
        {
            TrainOneTime();
        }
    }
    void StartTraining()
    {
        isTraining = !isTraining;
        if (isTraining)
        {
            Debug.Log("Bat dau training AI.....");
            UpdateConsole("Bat dau train AI...\nAI se hoc tu dong");
        }
        else
        {
            Debug.Log("Dung training AI");
            UpdateConsole("Dung training AI.\nClick 'Test AI' de xem ket qua.");

        }
        UpdateUI();
    }
    void TrainOneTime()
    {
        // Train 1 lan
        trainingCount++;
        // Reset vi tri
        agentPos = 0; // Reset vi tri AI ve 0
        steps = 0; // Reset so buoc da di ve 0

        //AI di tu vi tri 0 den vi tri muc tieu 3
        while (steps < maxSteps && agentPos != goalPos)
        {
            // -- AI se chon hanh dong
            string action = ChooseAction();
            // Thuc hien hanh dong
            DoAction(action);
            float reward = CalculateReward();

            // -- Cap nhat Q-Table hoac Neural Network voi kinh nghiem moi
            UpdateAIBrain(action, reward);
            steps++;

            // kiem tra thanh cong
            if (agentPos == goalPos)
            {
                successCount++;
            }
            UpdateUI();
        }
    }
    string ChooseAction()
    {
        // AI chon hanh dong ngau nhien
        string[] actions = { "LEFT", "RIGHT" };
        // 30% la ngau nhien, 70% la dua vao kinh nghiem
        if (Random.Range(0f, 1f) < 0.3f)
        {
            //Chon ngau nhien (kham pha)
            return actions[Random.Range(0, 2)];
        }
        else
        {
            //su dung kinh nghiem: chon hanh dong tot nhat
            string bestAction = "RIGHT";
            float bestScore = GetAIScore("RIGHT");
            if (GetAIScore("LEFT") > bestScore)
            {
                bestAction = "LEFT";
            }
            return bestAction;
        }
    }
    void DoAction(string action)
    {
        // Thuc hien hanh dong
        if (action == "LEFT" && agentPos > 0)
        {
            agentPos--; // Di chuyen trai
        }
        else if (action == "RIGHT" && agentPos < 3)
        {
            agentPos++; // Di chuyen phai
        }
    }
    float CalculateReward()
    {
        // Tinh diem thuong cho thanh cong
        if (agentPos == goalPos)
        {
            return 100f; // Thanh cong
        }
        else
        {
            return -1f; // Moi buoc tru 1 diem
        }
    }
    float GetAIScore(string action)
    {
        // Lay diem cua hanh dong tu Q-Table hoac Neural Network
        string key = agentPos + "_" + action;
        if (aibrain.ContainsKey(key))
        {
            return aibrain[key];
        }
        else
        {
            return 0f; // Neu chua co kinh nghiem, diem la 0
        }
    }
    void GetAIScore(string action, float reward)
    {
        // lay diem tu kinh nghiem cuar AI
        string key = agentPos + "_" + action;
        // This method is not used and has an invalid return statement for void.
        // Consider removing or refactoring if needed.
    }
    void UpdateAIBrain(string action, float reward)
    {
        // Cap nhat kinh nghiem AI
        string key = agentPos + "_" + action;
        // Cong thuc hoc: diem moi = diem cu + (Diem thuong - diem cu) * learningRate (chang han 0.1)
        float oldScore = GetAIScore(action);
        float newScore = oldScore + (reward - oldScore) * 0.1f; // learningRate = 0.1
        aibrain[key] = newScore;
    }
    void TestAI()
    {
        //Test sau training
        Debug.Log("Bat dau test AI...");
        Debug.Log("TestAI function called."); // debug log
        string consoleOutput = "=========Test AI Result=========\n";
        agentPos = 0; // Reset vi tri AI ve 0
        steps = 0; // Reset so buoc da di ve 0
        consoleOutput += $"Bat dau o vi tri {agentPos}, muc tieu o {goalPos}\n";
        Debug.Log(consoleOutput);
        while (steps < maxSteps && agentPos != goalPos)
        {
            // AI chon hanh dong tot nhat dua tren kinh nghiem
            string action = GetBestAction();
            DoAction(action);
            string stepLog = $"Buoc {steps + 1} : '{action}' -> Vi tri: {agentPos}\n";
            consoleOutput += stepLog + "\n";
            Debug.Log(stepLog);
            steps++;
        }
        if (agentPos == goalPos)
        {
            string successLog = $"AI da den muc tieu {goalPos} sau {steps} buoc.\n";
            consoleOutput += successLog;
            Debug.Log(successLog);
        }
        else
        {
            string failureLog = $"AI khong den muc tieu {goalPos} trong {maxSteps} buoc.\n";
            consoleOutput += failureLog;
            Debug.Log(failureLog);
        }
        consoleOutput += $"Tong so buoc: {steps}, So lan training: {trainingCount}, So lan thanh cong: {successCount}\n";
        Debug.Log(consoleOutput);
        UpdateConsole(consoleOutput);
        consoleOutput = "=================================";
        Debug.Log(consoleOutput);
        UpdateConsole(consoleOutput);
    }
    string GetBestAction()
    {
        // Lay hanh dong tot nhat dua tren Q-Table
        string bestAction = "RIGHT";
        float bestScore = GetAIScore("RIGHT");
        if (GetAIScore("LEFT") > bestScore)
        {
            bestAction = "LEFT";
        }
        return bestAction;
    }
    void UpdateUI()
    {
        //cap nhat giao dien
        if (infoText != null)
        {
            float successRate = trainingCount > 0 ? (float)successCount / trainingCount * 100f : 0f;
            string status = isTraining ? "Dang Train" : "Dung;";
            infoText.text = $"AI traininig \n" +
                            $"So lan training: {trainingCount}\n" +
                            $"So lan thanh cong: {successCount}\n" +
                            $"Ty le thanh cong: {successRate:F2}%\n" +
                            $"Kinh nghiem AI: {aibrain.Count}\n" +
                            $"Trang thai: {status}";
            infoText.text = $"Training Count: {trainingCount}\nSuccess Count: {successCount}\nCurrent Position: {agentPos}\nGoal Position: {goalPos}\nSteps Taken: {steps}/{maxSteps}";
        }
        if (trainButton != null)
        {
            // trainButton.GetComponentInChildren<Text>().text = isTraining ? "Stop Training" : "Start Training";
        }
    }
    void UpdateConsole(string message)
    {
        //cap nhat console
        if (consoleText != null)
        {
            consoleText.text = message;
        }
    }
}
