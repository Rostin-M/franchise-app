import { useEffect, useState } from 'react'
import { request } from '../api'

export default function ProductsPage({ branch, onBack }) {
  const [products, setProducts] = useState([])
  const [name, setName] = useState('')
  const [stock, setStock] = useState('')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    request(`/branches/${branch.id}/products`)
      .then(setProducts)
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false))
  }, [branch.id])

  async function handleSubmit(event) {
    event.preventDefault()
    setError('')
    try {
      const created = await request(`/branches/${branch.id}/products`, {
        method: 'POST',
        body: JSON.stringify({ name, stock: stock === '' ? null : Number(stock) }),
      })
      setProducts([...products, created])
      setName('')
      setStock('')
    } catch (err) {
      setError(err.message)
    }
  }

  async function handleUpdateStock(event, productId) {
    event.preventDefault()
    setError('')
    const value = event.target.elements.stock.value
    try {
      const updated = await request(`/products/${productId}/stock`, {
        method: 'PATCH',
        body: JSON.stringify({ stock: value === '' ? null : Number(value) }),
      })
      setProducts(products.map((p) => (p.id === updated.id ? updated : p)))
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <section>
      <button onClick={onBack}>Back</button>
      <h2>Products of {branch.name}</h2>
      <form onSubmit={handleSubmit}>
        <input value={name} onChange={(e) => setName(e.target.value)} placeholder="Product name" />
        <input type="number" min="0" value={stock} onChange={(e) => setStock(e.target.value)} placeholder="Stock" />
        <button type="submit">Create</button>
      </form>
      {error && <p style={{ color: 'red' }}>{error}</p>}
      {loading ? <p>Loading...</p> : (
        <ul>
          {products.map((p) => (
            <li key={p.id}>
              <form onSubmit={(e) => handleUpdateStock(e, p.id)}>
                <span>{p.name} </span>
                <input name="stock" type="number" min="0" defaultValue={p.stock} />
                <button type="submit">Update stock</button>
              </form>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}