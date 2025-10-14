using System.Collections.Generic;
using UnityEngine;

namespace FlappyBird
{
    /// <summary>
    /// Spawns and manages pipe object pooling.
    /// </summary>
    public class PipeSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject pipePrefab;
        [SerializeField] private float spawnRate = 2f;
        [SerializeField] private float minGapY = -1f;
        [SerializeField] private float maxGapY = 2f;
        [SerializeField] private float verticalGap = 2.2f;

        private float spawnTimer;
        private readonly List<Pipe> pooledPipes = new List<Pipe>();

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing) return;
            
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnRate)
            {
                spawnTimer = 0f;
                SpawnPipe();
            }
        }

        /// <summary>
        /// Gets a pipe from pool or creates new one if pool is empty.
        /// </summary>
        private Pipe GetPooledPipe()
        {
            if (pooledPipes.Count > 0)
            {
                var pipe = pooledPipes[0];
                pooledPipes.RemoveAt(0);
                return pipe;
            }
            return CreatePipe();
        }

        /// <summary>
        /// Creates a new pipe instance.
        /// </summary>
        private Pipe CreatePipe()
        {
            var pipeObject = Instantiate(pipePrefab, transform.position + Vector3.right * 10f, 
                                        transform.rotation, transform);
            return pipeObject.AddComponent<Pipe>();
        }

        /// <summary>
        /// Returns pipe to pool for reuse.
        /// </summary>
        private void RecyclePipe(Pipe pipe)
        {
            pipe.OnRecycle -= RecyclePipe;
            pipe.ResetPipe();
            pipe.gameObject.SetActive(false);
            pooledPipes.Add(pipe);
        }

        /// <summary>
        /// Spawns a pipe at random height with configured gap.
        /// </summary>
        private void SpawnPipe()
        {
            var pipe = GetPooledPipe();
            pipe.transform.position = transform.position + Vector3.right * 10f + 
                                     Vector3.up * Random.Range(minGapY, maxGapY);
            pipe.OnRecycle += RecyclePipe;
            pipe.gameObject.SetActive(true);
            pipe.SetVerticalGap(verticalGap);
        }
    }
}
