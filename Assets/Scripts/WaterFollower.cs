using UnityEngine;

public class PipeFollower : MonoBehaviour
{
    [Header("파이프 뼈대 경로 (시작~끝 순서대로)")]
    public Transform[] pathBones; 
    
    [Header("이동 속도")]
    public float moveSpeed = 5f;
    
    [Header("회전 부드러움")]
    public float rotationSpeed = 10f;

    private int currentTargetIndex = 0;
    private int direction = 1; // 1: 앞으로, -1: 뒤로

    void Update()
    {
        // 뼈대가 할당되지 않았거나, 마지막 뼈에 도달하면 정지
        if (pathBones == null || pathBones.Length == 0)
            return;
        if(currentTargetIndex >= pathBones.Length|| currentTargetIndex < 0 ){
           direction = direction * -1; // 마지막 뼈에 도달하면 방향 반전
           currentTargetIndex += direction; // 반전 후 다음 뼈로 이동
        }

        Transform targetBone = pathBones[currentTargetIndex];

        // 1. 위치 이동: 현재 캡슐 위치에서 타겟 뼈의 위치로 이동
        transform.position = Vector3.MoveTowards(transform.position, targetBone.position, moveSpeed * Time.deltaTime);


        Vector3 moveDirection = (targetBone.position - transform.position).normalized;

        if(moveDirection != Vector3.zero)
        {
            Vector3 lookDirection = moveDirection;

            if(Vector3.Dot(transform.forward, lookDirection) < 0)
            {
                lookDirection = -moveDirection; // 뒤로 가는 경우 회전 방향을 반대로
            }
            // 2. 방향 회전: 캡슐이 꺾이는 파이프 방향을 자연스럽게 바라보게 만듦
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            // targetRotation.x = -90; 
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // 3. 타겟 도달 체크: 현재 뼈 위치에 거의 도달하면 다음 뼈로 타겟을 넘김
        if (Vector3.Distance(transform.position, targetBone.position) < 0.1f)
        {
            currentTargetIndex += direction;
        }
    }

    // (선택) 캡슐 이동을 처음부터 다시 시작하고 싶을 때 호출하는 함수
    public void ResetPath()
    {
        currentTargetIndex = 0;
        if (pathBones.Length > 0)
        {
            transform.position = pathBones[0].position;
            transform.rotation = pathBones[0].rotation;
        }
    }
}