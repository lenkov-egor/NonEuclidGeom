using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour
{
    public Camera cam;
    public Portal link_portal;
    public MeshRenderer mesh_renderer;

    public Renderer renderer;

    RenderTexture view_tex;
    [HideInInspector] public List<GameObject> travellers = new List<GameObject> { };

    int dot;

    void Start()
    {
        view_tex = new RenderTexture(Screen.width, Screen.height, 0);
        link_portal.cam.gameObject.SetActive(false);

    }

    void Update()
    {
        //mesh_renderer.enabled = false;
    }

    void LateUpdate()
    {

        //Перемещение
        for (int i = 0; i < travellers.Count; i++)
        {
            dot = (int)Mathf.Sign(Vector3.Dot(link_portal.mesh_renderer.transform.forward, link_portal.transform.position - link_portal.cam.transform.position));
            if (Vector3.Angle(mesh_renderer.transform.forward * dot, transform.position - travellers[i].transform.position) > 90)
            {
                travellers[i].transform.position = travellers[i].transform.position - transform.position + link_portal.transform.position;
                travellers.RemoveAt(i);
                i--;
                link_portal.Render();
            }
        }

        Render();
    }

    public void Render()
    {
        //if (GameManager.VisibleFromCamera(renderer, Camera.main))
        //{
            //Изменение куба
            float halfHeight = Camera.main.nearClipPlane * Mathf.Tan(Camera.main.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float halfWidth = halfHeight * Camera.main.aspect;
            float dstToNearClipPlaneCorner = new Vector3(halfWidth, halfHeight, Camera.main.nearClipPlane).magnitude;
            bool camFacingSameDirAsPortal = Vector3.Dot(transform.forward, transform.position - Camera.main.transform.position) > 0;
            mesh_renderer.transform.localScale = new Vector3(mesh_renderer.transform.localScale.x, mesh_renderer.transform.localScale.y, dstToNearClipPlaneCorner);
            mesh_renderer.transform.localPosition = Vector3.forward * dstToNearClipPlaneCorner * ((camFacingSameDirAsPortal) ? 0.5f : -0.5f);

            //Изменение камеры
            link_portal.cam.transform.position = Camera.main.transform.position - transform.position + link_portal.transform.position;
            link_portal.cam.transform.rotation = Camera.main.transform.rotation;

            //Плоскость отсечения
            dot = (int)Mathf.Sign(Vector3.Dot(link_portal.mesh_renderer.transform.forward, link_portal.transform.position - link_portal.cam.transform.position));
            Vector3 camSpacePos = link_portal.cam.worldToCameraMatrix.MultiplyPoint(link_portal.transform.position); //- link_portal.mesh_renderer.transform.forward * 0.5f * dot);
            Vector3 camSpaceNormal = link_portal.cam.worldToCameraMatrix.MultiplyVector(link_portal.mesh_renderer.transform.forward) * dot;
            float camSpaceDst = -Vector3.Dot(camSpacePos, camSpaceNormal);
            Vector4 clipPlane = new Vector4(camSpaceNormal.x, camSpaceNormal.y, camSpaceNormal.z, camSpaceDst);
            link_portal.cam.projectionMatrix = Camera.main.CalculateObliqueMatrix(clipPlane);

            //Создание текстуры
            link_portal.mesh_renderer.enabled = false;
            link_portal.cam.Render();
            link_portal.mesh_renderer.enabled = true;

            link_portal.cam.targetTexture = view_tex;
            mesh_renderer.material.SetTexture("_MainTex", view_tex);
            //}
            //else //if (link_portal.cam.gameObject.activeSelf)
            //{
            //    //link_portal.cam.gameObject.SetActive(false);
            //    var test_tex = new Texture2D(1, 1);
            //    test_tex.SetPixel(0, 0, Color.magenta);
            //    test_tex.Apply();
            //    mesh_renderer.material.SetTexture("_MainTex", test_tex);
        //}
    }
}
