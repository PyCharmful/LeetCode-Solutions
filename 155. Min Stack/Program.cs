public class MinStack {
    private Stack<int> mainStack;
    private Stack<int> minStack;
    public MinStack() {
        mainStack = new Stack<int>();
        minStack = new Stack<int>();
    }
    
    public void Push(int value) {
        mainStack.Push(value);
        value = Math.Min( value, ( (minStack.Count != 0) ?  minStack.Peek() : value) );
        minStack.Push(value);
    }
    
    public void Pop() {
        mainStack.Pop();
        minStack.Pop();
    }
    
    public int Top() {
        return mainStack.Peek();
    }
    
    public int GetMin() {
        return minStack.Peek();
    }
}

/**
 * Your MinStack object will be instantiated and called as such:
 * MinStack obj = new MinStack();
 * obj.Push(value);
 * obj.Pop();
 * int param_3 = obj.Top();
 * int param_4 = obj.GetMin();
 */