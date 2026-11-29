using JetBrains.Annotations;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using static RoomNode;

public class RendererDungeon : MonoBehaviour
{

 //references for inspector 

    public GameObject spawnPrefab;
    public GameObject NormalPrefab;
    public GameObject HealingPrefab;
    public GameObject BossPrefab;

    public GameObject HallwayPrefab;
    public GameObject doorBlocker;

    private DungeonGeneration generator; //referecnes to the generator and graph 
    private DungeonGraph graph;


    private List<GameObject> spawnedRooms = new List<GameObject>(); //store the spawned rooms so i can know where it was spawned so it can place the hallways
    public float verticalSpacing = 45f;
    public float hallwayLength = 5f;



    private void Awake()
    {
        generator = GetComponent<DungeonGeneration>(); //initialsie 
    }

    private void Start()
    {
        graph = generator.getGraph(); //initialise 

        spawnRooms(); //call the function
        spawnHalls();
    }
    
   

    // the room types r  connect with the prefanbs 

    //reference to the graph 

    private GameObject AssignPrefab(RoomNode.roomType type)
    {
        if (type == RoomNode.roomType.Spawn)
        {
            return spawnPrefab;
        }

        if (type == RoomNode.roomType.Normal)
        {
            return NormalPrefab;
        }

        if (type == RoomNode.roomType.Healing)
        {
            return HealingPrefab;
        }

        if (type == RoomNode.roomType.Boss)
        {
            return BossPrefab;
        }

            return null;
    }

    public void spawnRooms()
    {

        for (int i = 0; i < generator.roomTypes.Count; i++)
        {

            RoomNode room = graph.Find(i);   //find out what room(i) it is 

            GameObject prefab = AssignPrefab(room.getRoom());  //assign the prefab of the room to it 

            Vector2 position = new Vector2(0, -i * verticalSpacing);  //establish its the position

            GameObject spawnedRoom = Instantiate(prefab, position, Quaternion.identity); //actually spawn it  then 

            spawnedRooms.Add(spawnedRoom); //add to the list that we have spawned aroom

        }
    }

    public void spawnHalls()
    {
        for (int i = 0; i < generator.roomTypes.Count; i++)

        {     
            RoomNode room = graph.Find(i); //same logic as above with finding room 

            foreach (RoomNode connection in room.getConnections()) //use the getter from the node to find out what connects per each room. uses the id 
            {
                //get the positions for the room and the one its connected to
                Vector2 roomPosition = spawnedRooms[room.getId()].transform.position;
                Vector2 ConnectedPosition = spawnedRooms[connection.getId()].transform.position;

                //midpoint is the origin point so need to calculate the middle what the middle of  the two rooms are
                Vector2 hallwayPos = (roomPosition + ConnectedPosition) / 2;

                //actually spawn the hallway

                Instantiate(HallwayPrefab, hallwayPos, Quaternion.identity);
            }
        
        }
    }    



    

}
