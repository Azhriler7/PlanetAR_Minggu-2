using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AturDeskripsi : MonoBehaviour
{
    [Header("Deskripsi Planet")]
    public TracableAR[] ar;
    public string[] nama;
    [TextArea]
    public string[] deskripsi;

    [Header("UI Deskripsi")]
    public Text txtNama;
    public Text txtDeskripsi;

    // Start
    void Start()
    {
        txtNama.transform.parent.gameObject.SetActive(false);
        txtDeskripsi.transform.parent.gameObject.SetActive(false);
    }

    // Update
    void Update()
    {
        bool adaMarker = false;

        for (int i = 0; i < ar.Length; i++)
        {
            if (ar[i].getMarker())
            {
                adaMarker = true;
                txtNama.text = nama[i];
                txtDeskripsi.text = deskripsi[i];
            }
        }

        txtNama.transform.parent.gameObject.SetActive(adaMarker);
        txtDeskripsi.transform.parent.gameObject.SetActive(adaMarker);
    }
}