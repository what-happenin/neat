export default defineNuxtPlugin((nuxtApp) => {
  const router = useRouter()

  router.beforeEach((to, from, next) => {
    console.log('--- Router BeforeEach ---')
    console.log('From:', from.fullPath)
    console.log('To:', to.fullPath)
    next()
  })

  router.afterEach((to, from) => {
    console.log('--- Router AfterEach ---')
    console.log('Navigated to:', to.fullPath)
  })

  router.onError((error) => {
    console.error('--- Router Error ---', error)
  })
})
