using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameLoopManager : MonoBehaviour
{
    public TextMeshProUGUI statusText; // Optional legacy UI Text; swap to TMP_Text if using TextMeshPro

    public bool hasMeds;
    public bool logsRead;
    public bool engineRepaired;

    public bool PedestalTook;
    public bool PedestalSet;

    public bool wires;
    public bool soldering_iron;
    public bool serverRepaired;

    public bool contactIdAcquired;
    public bool contacted;

    public bool Completed;

    public AudioClip failClip;
    [Range(0f,1f)] public float failVol = 0.1f;
    public AudioClip passClip;
     [Range(0f,1f)] public float passVol = 0.1f;
    public AudioClip selectClip;
     [Range(0f,1f)] public float selectVol = 0.1f;

     public AudioClip EngineClip;
     [Range(0f,1f)] public float EngineVol = 0.1f;
     public AudioSource AS;
    PlayerMove pm;
    private void Start()
    {
        SetStatus("You are very derranged, so try finding them in a cold place");
        pm = FindFirstObjectByType<PlayerMove>();
        AS.clip = EngineClip;
        AS.volume = EngineVol;
        AS.Stop();
        AS.loop = true;
        AS.transform.position = Camera.main.transform.position;
    }

    public void OnEnteredRoom(string roomName)
    {
        if (!string.IsNullOrEmpty(roomName))
            Debug.Log("Entered room: " + roomName);
    }

    public void OnItemClicked(RoomItemData item)
    {
        if (item == null) return;

        switch (item.actionKey)
        {
            case "Meds":
                hasMeds = true;
                pm.isDrunk = false;
                SetStatus("Got Meds! Next: Check Logs on a screen based device.", false, false);
                break;

            case "Logs":
                if (!hasMeds)
                {
                    SetStatus("Too dizzy/messed up to read Logs—grab Meds first!");
                }
                else
                {
                    logsRead = true;
                    SetStatus("Logs read:\">Engines overheated, auto shutdown, \n>pilot went to restart, thirsty, accidentally accquired containment sample\n>Kept it in place, felt derranged after\"\nHead to the place where the engine is controlled", false, false);
                }
                break;

            case "Engine":
                if (!hasMeds)
                {
                    SetStatus("Can't work on the Engine yet—find Meds first!");
                }
                else if (!logsRead)
                {
                    SetStatus("Read the Logs first so you know what's wrong with the Engine!");
                }
                else
                {
                    engineRepaired = true;
                    SetStatus("Engine repaired! Now Find the sample that made you drunk", false, false);
                    AS.Play();
                }
                break;
            
            case "SampleTaken":
                if (!hasMeds)
                {
                    SetStatus("Too derranged to handle sample");
                }
                else if(!logsRead)
                {
                    SetStatus("What is the thing you are looking at dear?Check the logs first");
                }
                else if (!engineRepaired)
                {
                    SetStatus("You can easily trip the sample while starting the engine, so start it first");
                }
                else
                {
                    PedestalTook = true;
                    SetStatus("Good, find the teleportation pedestal and transfer the sample to the labs", false, false);
                }
                break;
            
            case "SamplePut":
                  if (!hasMeds)
                {
                    SetStatus("Too derranged to handle sample");
                }
                else if(!logsRead)
                {
                    SetStatus("What is the thing you are looking at dear?Check the logs first");
                }
                else if (!engineRepaired)
                {
                    SetStatus("You can easily trip the sample while starting the engine, so start it first");
                }
                else if (!PedestalTook)
                {
                    SetStatus("Are you going to transfer air, find the sample first.");
                }
                else
                {
                    PedestalSet = true;
                    SetStatus("Great. Wait a minute, the server broke down, quickly check and repair the server", false, false);
                }
                break;

                case "wires":
                    if (!hasMeds)
                    {
                        SetStatus("Too derranged to use/accquire");
                    }
                    else if(!logsRead)
                    {
                        SetStatus("Server is up, no need for this, read logs instead");
                    }
                    else if (!engineRepaired)
                    {
                        SetStatus("Engine must be started rather than scrambing");
                    }
                    else if (!PedestalTook || !PedestalSet)
                    {
                        SetStatus("I gotta transfer the sample first.");
                    }
                    else
                    {
                        wires = true;
                        SetStatus("Wires accquired, try to find the soldering iron, if you have go repair the server", false, false);
                    }
                    break;
                
                case "soldering_iron": 
                     if (!hasMeds)
                    {
                        SetStatus("Too derranged to use/accquire");
                    }
                    else if(!logsRead)
                    {
                        SetStatus("Server is up, no need for this, read logs instead");
                    }
                    else if (!engineRepaired)
                    {
                        SetStatus("Engine must be started rather than scrambling");
                    }
                    else if (!PedestalTook || !PedestalSet)
                    {
                        SetStatus("I gotta transfer the sample first");
                    }
                    else
                    {
                        soldering_iron = true;
                        SetStatus("Soldering iron accquired, try to find the wires, if you have go repair the server", false, false);
                    }
                    break;

            case "Server":
                     if (!hasMeds)
                    {
                        SetStatus("Too derranged to use/accquire");
                    }
                    else if(!logsRead)
                    {
                        SetStatus("Server is up, no need for this, read logs first");
                    }
                    else if (!engineRepaired)
                    {
                        SetStatus("Server seems up, start engine first");
                    }
                    else if (!PedestalTook || !PedestalSet)
                    {
                        SetStatus("Server's fine, transfer the sample first.");
                    }
                    else if(!wires || !soldering_iron)
                    {
                    SetStatus("You need a soldeering iron, wires to repair the server, they are held by different containers of the same kind");
                    }
                    else
                    {
                        serverRepaired = true;
                        SetStatus("Server is repaired now go communicate with the authorities using the communication device", false, false);
                    }
                    break;

            case "communicationID":
                 if (!hasMeds)
                    {
                        SetStatus("Too derranged to find");
                    }
                    else if(!logsRead)
                    {
                        SetStatus("You have to communicate the logs, read logs first");
                    }
                    else if (!engineRepaired)
                    {
                        SetStatus("Start the engine otherwise communication can stop");
                    }
                    else if (!PedestalTook || !PedestalSet)
                    {
                        SetStatus("Dear transfer the sample first before talking communicating");
                    }
                    else if(!wires || !soldering_iron || !serverRepaired)
                    {
                    SetStatus("Repair the server first");
                    }
                else
                {
                    contactIdAcquired = true;
                    SetStatus("Contact id accquired, now go contact the right authority", false, false);
                }
                break;

            case "communicationDevice":
                 if (!hasMeds)
                    {
                        SetStatus("Too derranged to use");
                    }
                    else if(!logsRead)
                    {
                        SetStatus("You have to communicate the logs, read logs first");
                    }
                    else if (!engineRepaired)
                    {
                        SetStatus("Start the engine otherwise communication can stop");
                    }
                    else if (!PedestalTook || !PedestalSet)
                    {
                        SetStatus("Dear transfer the sample first before talking communicating");
                    }
                    else if(!wires || !soldering_iron || !serverRepaired)
                    {
                    SetStatus("Repair the server first");
                    }
                    else if (!contactIdAcquired)
                {
                    SetStatus("Look for the Id to know who to contact, you had put that inside a pant's pocket. Where do you keep your pants?");
                }
                else
                {
                    contacted = true;
                    SetStatus("Successfully contacted, now go to the plot seat and steer the ship", false, false);
                }
                break;

            case "PilotSeat":
                if (!hasMeds)
                    {
                        SetStatus("Too derranged to pilot");
                    }
                    else if(!logsRead)
                    {
                        SetStatus("Are you going to pilot as if nothing happened, read the logs first");
                    }
                    else if (!engineRepaired)
                    {
                        SetStatus("Start the engine first");
                    }
                    else if (!PedestalTook || !PedestalSet)
                    {
                        SetStatus("Transfer the sample first so that you are safe");
                    }
                    else if(!wires || !soldering_iron || !serverRepaired)
                    {
                    SetStatus("Repair the server first for communicatio");
                    }
                    else if (!contactIdAcquired || !contacted)
                {
                    SetStatus("Communicate with the authorities quickly.");
                }
                else
                {
                    Completed = true;
                    SetStatus("Congratulations! You made it for now atleast..", false, false);
                    StartCoroutine(Endgame());  
                }
                break;
            default:
                SetStatus(item.itemName, true);
                break;
        }
    }

     IEnumerator Endgame()
     {
            yield return new WaitForSecondsRealtime(0.8f);
           SceneManager.LoadScene(2);
     }

     private void SetStatus(string msg, bool quiet = false, bool fail = true)
    {
        Debug.Log(msg);

        if (statusText != null)
            statusText.text = msg;
        
        if(quiet)
            AudioSource.PlayClipAtPoint(selectClip, Camera.main.transform.position, selectVol);
        else if (fail)
        {
             AudioSource.PlayClipAtPoint(failClip, Camera.main.transform.position, failVol);
        }
        else   
            AudioSource.PlayClipAtPoint(passClip, Camera.main.transform.position, passVol);
    }
}
