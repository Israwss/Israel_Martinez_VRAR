using UnityEngine;
using Vuforia;
using System.Collections;
using System.Collections.Generic;

public class Move : MonoBehaviour
{
    public GameObject model;
    public ObserverBehaviour[] ImageTargets;
    public int currentTarget;
    public float speed = 1.0f;
    public bool isMoving = false;

    private Animator _animator;

    void Start()
    {
        // Busca el Animator en el modelo o en sus hijos
        _animator = model.GetComponent<Animator>();
        if (_animator == null)
            _animator = model.GetComponentInChildren<Animator>();
    }

    public void MoveToNextTarget()
    {
        if (!isMoving)
            StartCoroutine(MoveModel());
    }

    private IEnumerator MoveModel()
    {
        isMoving = true;

        ObserverBehaviour target = GetNextDetectedTarget();
        if (target == null)
        {
            isMoving = false;
            yield break;
        }

        // Activar animación de caminar
        if (_animator != null)
            _animator.SetBool("isWalking", true);

        Vector3 startPosition = model.transform.position;
        Vector3 endPosition = target.transform.position;

        // Opcional: rotar el modelo hacia el destino
        Vector3 direction = (endPosition - startPosition).normalized;
        if (direction != Vector3.zero)
            model.transform.rotation = Quaternion.LookRotation(direction);

        float journey = 0f;
        while (journey <= 1f)
        {
            journey += Time.deltaTime * speed;
            model.transform.position = Vector3.Lerp(startPosition, endPosition, journey);
            yield return null;
        }

        // Volver a idle al llegar
        if (_animator != null)
            _animator.SetBool("isWalking", false);

        currentTarget = (currentTarget + 1) % ImageTargets.Length;
        isMoving = false;
    }

    private ObserverBehaviour GetNextDetectedTarget()
    {
        foreach (ObserverBehaviour target in ImageTargets)
        {
            if (target != null &&
                (target.TargetStatus.Status == Status.TRACKED ||
                 target.TargetStatus.Status == Status.EXTENDED_TRACKED))
                return target;
        }
        return null;
    }
}