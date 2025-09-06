using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ObjectsManager : MonoBehaviour
{
    //detectar a colisão
    [SerializeField]
    ARRaycastManager raycastManager;
    
    //lista de colisões
    List<ARRaycastHit> hits = new List<ARRaycastHit>();

    //objetos para inserir no plano
    [SerializeField]
    GameObject[] objectsPrefab;

    int indexObject;

    //Camera AR
    Camera arCamera;

    //objeto já criano na cena que o usuário irá interagir
    GameObject spawnedObject;


    // Start is called before the first frame update
    void Start()
    {
        spawnedObject = null;
        arCamera = GameObject.Find("AR Camera").GetComponent<Camera>();
        indexObject = 0;
    }

    // Update is called once per frame
    void Update()
    {
        //sai se não estiver em contato com a tela
        if (Input.touchCount == 0) return;
        //armazena a colisão
        RaycastHit hit;
        //armazena todas as colizões obtidas a partir de um ponto
        Ray ray = arCamera.ScreenPointToRay(Input.GetTouch(0).position);
        //verifica se ocorreu colisão na posicão clicada no plano
        //marmazena as colisões em m_Hits
        if (raycastManager.Raycast(Input.GetTouch(0).position, hits))
        {
            //verifica se é o primeiro toque e não foi criado objetos na cena
            if (Input.GetTouch(0).phase == TouchPhase.Began && spawnedObject == null)
            {
                if (Physics.Raycast(ray, out hit))
                {
                    //fala que o objeto spawnnado é o que o usuário clicou 
                    //
                    if (hit.collider.gameObject.tag == "ItemSpawn")
                    {
                        spawnedObject = hit.collider.gameObject;
                    }
                    else
                    {
                        SpawnPrefab(hits[0].pose.position);
                    }
                }
            }
            //movimenta o objeto que foi spawnnado para outro lugar
            else if (Input.GetTouch(0).phase == TouchPhase.Moved && spawnedObject != null)
            {
                spawnedObject.transform.position = hits[0].pose.position;
            }
            //reseta objeto espawnnado
            if (Input.GetTouch(0).phase == TouchPhase.Ended)
            {
                spawnedObject = null;
            }
        }
    }

    private void SpawnPrefab(Vector3 spawnPosition)
    {
        spawnedObject = Instantiate(objectsPrefab[indexObject], spawnPosition, Quaternion.identity);
    }

    public void ChangeObject(int index)
    {
        indexObject = index;
    }
}
