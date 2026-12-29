using static System.Console;

string path = "/home/";
var sol = new Solution();
WriteLine(sol.SimplifyPath(path));

public class Solution {
	public string SimplifyPath(string path)
	{
		var stack = new Stack<string>();
		var splitted = path.Split('/');
		foreach(string c in splitted)
		{
			if (c == "." || c == "")
			{
				continue;
			}
			if (c == "..")
			{
				if (stack.Count > 0)
				{
					stack.Pop();
				}
			}
			else stack.Push(c);
		}
		return "/" + string.Join("/", stack.Reverse());
		
	}
	
}
