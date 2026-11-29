import { useEffect, useState } from 'react'
import { request } from '../api'

export default function FranchisesPage({ onSelect }) {
  const [franchises, setFranchises] = useState([])
  const [name, setName] = useState('')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    request('/franchises')
      .then(setFranchises)
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false))
  }, [])

  async function handleSubmit(event) {
    event.preventDefault()
    setError('')
    try {
      const created = await request('/franchises', {
        method: 'POST',
        body: JSON.stringify({ name }),
      })
      setFranchises([...franchises, created])
      setName('')
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <section>
      <h2>Franchises</h2>
      <form onSubmit={handleSubmit}>
        <input value={name} onChange={(e) => setName(e.target.value)} placeholder="Franchise name" />
        <button type="submit">Create</button>
      </form>
      {error && <p style={{ color: 'red' }}>{error}</p>}
      {loading ? <p>Loading...</p> : (
        <ul>
          {franchises.map((f) => (
            <li key={f.id}>
              <button onClick={() => onSelect(f)}>{f.name}</button>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}