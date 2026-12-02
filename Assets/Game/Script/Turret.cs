using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Turret : MonoBehaviour
{
  [Header("Rotation")]
  [SerializeField] private Transform head;
  [SerializeField] private float turnSpeed = 8f;
  [SerializeField] private float angleOffset = 0f;
  
  private TurretData data;
  private Enemy target;
  private float fireCountdown = 0f;
  private Enemy _waypointsIndex;
  private Waypoints _waypoints;
  private float _distanceTravelled = 0f;
  
  public float GetDistanceTravelled()
  {
    return _distanceTravelled;
  }
 
  public void Init(TurretData newData)
  {
    data = newData;
  }

  private void Update()
  {
    if (data == null)return;
    
    FindTarget();
    
    
    if (target == null) return;

    Aim();
    
    fireCountdown -= Time.deltaTime;
    if (fireCountdown <= 0f)
    {
      Shoot();
      fireCountdown = 1f / data.GetFireRate();
    }

  }
  
  private void FindTarget()
  {
    target = null;
    float bestDistance = -1f;
    Collider[] colliders = Physics.OverlapSphere(head.position, data.GetRange());

    foreach (Collider col in colliders)
    {
      Enemy enemy = col.GetComponent<Enemy>();
      if (enemy != null && GetDistanceTravelled() < bestDistance)
      {
        target = enemy;
        return;
      }  
    }
  } 

  private void Aim()
  {
    if (head == null) return;
    
    Vector3 direction = target.transform.position - head.position;
    direction.y = 0f;
    
    Quaternion targetRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0, angleOffset, 0);
    head.rotation = Quaternion.Slerp(head.rotation, targetRotation, Time.deltaTime * turnSpeed);

  }

  private void Shoot()
  {
    if (data.GetProjectilePrefab() == null)
    {
      target.TakeDamage(data.GetDamage());
      return;
    }

    Vector3 start = transform.position + Vector3.up;
    if (head != null)
    {
      start = head.position;
    }  
    
    GameObject bullet = Instantiate(data.GetProjectilePrefab(), start, Quaternion.identity);
    Projectile projectile = bullet.GetComponent<Projectile>();
    projectile.Init(target, data.GetDamage());
  }

  private void OnDrawGizmosSelected()
  {
    if (data == null) return;
    
    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(transform.position, data.GetRange());
  
  }
}
