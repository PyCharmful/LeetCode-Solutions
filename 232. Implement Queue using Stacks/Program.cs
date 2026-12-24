using static System.Console;

// List<string> comands = new List<string>() { "MyQueue", "push", "push", "peek", "pop", "empty" };
// // -1 means null
// List<int> input = new List<int>() { -1, 1, 2, -1, -1, -1 };

MyQueue obj = new MyQueue();
obj.Push(1);
obj.Push(2);
int param_3 = obj.Peek();
int param_2 = obj.Pop();
bool param_4 = obj.Empty();

WriteLine(param_2);
WriteLine(param_3);
WriteLine(param_4);

public class MyQueue {
    // Входной стек
    public Stack<int> stack1 { get; set; }
    // Выходной стек
    public Stack<int> stack2 { get; set; }
    public MyQueue() {
        stack1 = new Stack<int>(); 
        stack2 = new Stack<int>();
    }
    
    public void Push(int x) {
        stack1.Push(x);
    }
    
    public int Pop() {
        if(stack2.Count == 0)
        {
            while(stack1.Count > 0)
            {
                stack2.Push(stack1.Pop());
            }
        }
        return stack2.Pop();
    }
    
    public int Peek() {
        if(stack2.Count == 0)
        {
            while(stack1.Count > 0)
            {
                stack2.Push(stack1.Pop());
            }
        }
        return stack2.Peek();
    }
    
    public bool Empty() {
        return stack1.Count == 0 && stack2.Count == 0;
    }
}

/**
 * Your MyQueue object will be instantiated and called as such:
 * MyQueue obj = new MyQueue();
 * obj.Push(x);
 * int param_2 = obj.Pop();
 * int param_3 = obj.Peek();
 * bool param_4 = obj.Empty();
 */