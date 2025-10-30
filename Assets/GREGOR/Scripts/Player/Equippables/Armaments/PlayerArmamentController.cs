using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Net;
using UnityEngine.Serialization;
using PurrNet;

/*
    ~ PLAYER ARMAMENT CONTROLLER ~
    Controls equipped weapons/artifacts/etchings that each player has equipped, as well as calling firing/using logic on them.
    Also handles activating runes. 
*/


public class PlayerArmamentController : NetworkIdentity
{
   
    }










    //private void SpawnWeapon(GameObject prefab)
    //{
    //    if (activeArmament != null)
    //    {
    //        //ServerManager.Despawn(activeArmament); // destroy weapon on server, should propagate to clients?
    //        Destroy(activeArmament);
    //    }
    //    activeArmament = Instantiate(prefab, gameObject.transform); // instantiate weapon on client
    //    activeArmament.GetComponent<NetworkObject>().SetParent(this);
    //    activeArmament.transform.localPosition = new Vector3(0, 0.15f, 1f);

    //    SpawnWeaponServer(prefab);
    //}

    //[ServerRpc]
    //private void SpawnWeaponServer(GameObject prefab)
    //{
    //    //if (activeArmament != null && activeArmament.GetComponent<NetworkObject>().IsSpawned)
    //    //{
    //    //    ServerManager.Despawn(activeArmament); // destroy weapon on server, should propagate to clients?
    //    //    //Destroy(activeArmament);
    //    //}
    //    //activeArmament = Instantiate(prefab, gameObject.transform); // instantiate weapon on .... server?????
    //    //activeArmament.GetComponent<NetworkObject>().SetParent(this);
    //    //activeArmament.transform.localPosition = new Vector3(0, 0.15f, 1f);
    //    //ServerManager.Spawn(activeArmament, this.Owner); // spawn on server
    //    SpawnWeaponObservers(prefab);
    //}


    //[ObserversRpc(ExcludeOwner = true)]
    //private void SpawnWeaponObservers(GameObject prefab)
    //{
    //    if (activeArmament != null)
    //    {
    //        Destroy(activeArmament);
    //    }
    //    activeArmament = Instantiate(prefab, gameObject.transform); // instantiate weapon on client
    //    activeArmament.GetComponent<NetworkObject>().SetParent(this);
    //    activeArmament.transform.localPosition = new Vector3(0, 0.15f, 1f);
    //}
