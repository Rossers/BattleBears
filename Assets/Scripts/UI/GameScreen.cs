using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameScreen : UIScreen {
	
	void Update () {
        //We lock and hide our cursor
        Cursor.lockState = CursorLockMode.Locked;
        if (Input.GetKeyDown(KeyCode.Q))
        {
            //We unlock and show our cursor
            Cursor.lockState = CursorLockMode.None;
            UIManager.instance.Show<ExitPopup>();
        }
	}
}
