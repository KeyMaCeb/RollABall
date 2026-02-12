using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menu : MonoBehaviour
{
	// Cargar escena del juego
	public void Jugar()
	{
		SceneManager.LoadScene("Juego"); 
	}

	// Salir del juego
	public void Salir()
	{
		Application.Quit();
	}
}
