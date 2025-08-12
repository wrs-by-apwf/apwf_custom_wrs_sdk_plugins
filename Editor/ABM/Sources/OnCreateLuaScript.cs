using UnityEngine;

public class OnCreateLuaScript : MonoBehaviour {
	
	[TextArea(3,10)]
	public	string			luaScript	= "";
	public	bool			isEnabled	= true;
}
