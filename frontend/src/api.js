export async function request(path, options = {}) {
    const response = await fetch(`/api${path}`, {
        headers: { 'Content-Type': 'application/json' },
        ...options,
    })
    if (!response.ok) {
        const data = await response.json().catch(() => null)
        const message = data?.errors
            ? Object.values(data.errors).flat().join(' ')
            : 'Something went wrong. Please try again.'
        throw new Error(message)
    }
    return response.json()
}