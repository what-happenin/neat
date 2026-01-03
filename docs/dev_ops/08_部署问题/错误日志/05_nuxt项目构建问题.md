
.../02_ubuntu\351\203\250\347\275\262\344\270\216\346\233\264\346\226\260\346\214\207\345\215\227.md"                    | 68 ++++++++++++++++++++++++++++++++++++++++++++++++++++++++--------
 .../05_nuxt\351\241\271\347\233\256\346\236\204\345\273\272\351\227\256\351\242\230.md"                                  | 28 ++++++++++++++++++++++++++
 web/components/common/upload/Avatar.vue                                                                                  |  5 ++++-
 web/components/common/upload/Image.vue                                                                                   |  5 ++++-
 4 files changed, 96 insertions(+), 10 deletions(-)
 create mode 100644 "docs/dev_ops/08_\351\203\250\347\275\262\351\227\256\351\242\230/\351\224\231\350\257\257\346\227\245\345\277\227/05_nuxt\351\241\271\347\233\256\346\236\204\345\273\272\351\227\256\351\242\230.md"
hongjy@ubuntu:~/dataorg$ docker compose up -d --build --no-deps dataorg-nginx
Compose can now delegate builds to bake for better performance.
 To do so, set COMPOSE_BAKE=true.
[+] Building 40.6s (17/19)                                                                                                                                                       docker:default
 => [dataorg-nginx internal] load build definition from Dockerfile                                                                                                                         0.0s
 => => transferring dockerfile: 1.35kB                                                                                                                                                     0.0s
 => WARN: FromAsCasing: 'as' and 'FROM' keywords' casing do not match (line 4)                                                                                                             0.0s
 => WARN: FromAsCasing: 'as' and 'FROM' keywords' casing do not match (line 19)                                                                                                            0.0s
[+] Building 41.1s (18/19)                                                                                                                                                       docker:default
 => [dataorg-nginx internal] load build definition from Dockerfile                                                                                                                         0.0s
 => => transferring dockerfile: 1.35kB                                                                                                                                                     0.0s
 => WARN: FromAsCasing: 'as' and 'FROM' keywords' casing do not match (line 4)                                                                                                             0.0s
 => WARN: FromAsCasing: 'as' and 'FROM' keywords' casing do not match (line 19)                                                                                                            0.0s
 => [dataorg-nginx internal] load metadata for docker.io/library/nginx:1.25-alpine                                                                                                         0.2s
 => [dataorg-nginx internal] load metadata for docker.io/library/node:18-alpine                                                                                                            0.0s
 => [dataorg-nginx internal] load .dockerignore                                                                                                                                            0.0s
 => => transferring context: 312B                                                                                                                                                          0.0s
 => [dataorg-nginx web-build 1/6] FROM docker.io/library/node:18-alpine                                                                                                                    0.0s
 => [dataorg-nginx internal] load build context                                                                                                                                            0.0s
 => => transferring context: 40.60kB                                                                                                                                                       0.0s
 => [dataorg-nginx stage-2 1/4] FROM docker.io/library/nginx:1.25-alpine@sha256:516475cc129da42866742567714ddc681e5eed7b9ee0b9e9c015e464b4221a00                                           0.0s
 => CACHED [dataorg-nginx web-build 2/6] WORKDIR /app                                                                                                                                      0.0s
 => CACHED [dataorg-nginx web-build 3/6] COPY web/package*.json ./                                                                                                                         0.0s
 => CACHED [dataorg-nginx web-build 4/6] RUN npm ci --registry=https://registry.npmmirror.com                                                                                              0.0s
 => [dataorg-nginx web-build 5/6] COPY web/ .                                                                                                                                              0.0s
 => CACHED [dataorg-nginx stage-2 2/4] RUN apk add --no-cache tzdata &&     cp /usr/share/zoneinfo/Asia/Shanghai /etc/localtime &&     echo "Asia/Shanghai" > /etc/timezone                0.0s
 => CACHED [dataorg-nginx admin-build 3/6] COPY admin/package*.json ./                                                                                                                     0.0s
 => CACHED [dataorg-nginx admin-build 4/6] RUN npm ci --registry=https://registry.npmmirror.com                                                                                            0.0s  => CACHED [dataorg-nginx admin-build 5/6] COPY admin/ .                                                                                                                                   0.0s
 => CACHED [dataorg-nginx admin-build 6/6] RUN npm run build                                                                                                                               0.0s  => CACHED [dataorg-nginx stage-2 3/4] COPY --from=admin-build /app/dist /usr/share/nginx/html/admin                                                                                       0.0s
 => ERROR [dataorg-nginx web-build 6/6] RUN npm run generate                                                                                                                              40.8s ------                                                                                                                                                                                          
 > [dataorg-nginx web-build 6/6] RUN npm run generate:                                                                                                                                          0.452                                                                                                                                                                                           
0.452 > generate                                                                                                                                                                                0.452 > nuxt generate                                                                                                                                                                           
0.452                                                                                                                                                                                           
0.669 Nuxt 3.11.2 with Nitro 2.9.6
0.885 ℹ Using Nitro server preset: static
4.004 
4.004  WARN  Browserslist: caniuse-lite is outdated. Please run:
4.004   npx update-browserslist-db@latest
4.004   Why you should do it regularly: https://github.com/browserslist/update-db#readme
4.004 
4.198 ℹ Building client...
4.208 ℹ vite v5.2.11 building for production...
4.248 ℹ transforming...
14.45 components/account/contribute/EditPage.vue (278:30): Error when using sourcemap for reporting an error: Can't resolve original location of error.
14.45 components/account/contribute/EditPage.vue (278:30): Use of eval in "components/account/contribute/EditPage.vue" is strongly discouraged as it poses security risks and may cause issues with minification.
14.45 components/account/contribute/EditPage.vue (293:30): Error when using sourcemap for reporting an error: Can't resolve original location of error.
14.45 components/account/contribute/EditPage.vue (293:30): Use of eval in "components/account/contribute/EditPage.vue" is strongly discouraged as it poses security risks and may cause issues with minification.
18.98 ℹ ✓ 1953 modules transformed.
19.63 ℹ rendering chunks...
20.29 ℹ computing gzip size...
20.35 ℹ .nuxt/dist/client/_nuxt/iconfont.Borvl9nR.woff2        16.66 kB
20.35 ℹ .nuxt/dist/client/_nuxt/iconfont.DkHJZ0nW.woff         19.46 kB
20.35 ℹ .nuxt/dist/client/_nuxt/douyin.BvAggxWu.jpg            25.77 kB
20.35 ℹ .nuxt/dist/client/_nuxt/weixin.BsIaDskr.jpg            28.00 kB
20.35 ℹ .nuxt/dist/client/_nuxt/iconfont.C5x7QOCr.ttf          31.16 kB
20.35 ℹ .nuxt/dist/client/_nuxt/qq.CLWYFuqT.jpg                35.71 kB
20.35 ℹ .nuxt/dist/client/manifest.json                        42.48 kB │ gzip:   4.50 kB
20.35 ℹ .nuxt/dist/client/_nuxt/el-overlay.DBZ27Rv4.css         0.18 kB │ gzip:   0.15 kB
20.35 ℹ .nuxt/dist/client/_nuxt/home.CozH_NBb.css               0.67 kB │ gzip:   0.24 kB
20.35 ℹ .nuxt/dist/client/_nuxt/index.DMBnxWlc.css              1.04 kB │ gzip:   0.47 kB
20.36 ℹ .nuxt/dist/client/_nuxt/info.Cz2V54E0.css               1.09 kB │ gzip:   0.40 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-breadcrumb.Cdvm65bB.css      1.13 kB │ gzip:   0.37 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-scrollbar.DgVM_IK3.css       1.33 kB │ gzip:   0.44 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-skeleton.D2gX9wof.css        1.58 kB │ gzip:   0.54 kB
20.36 ℹ .nuxt/dist/client/_nuxt/ListTextFocus.BC9W1ESG.css      2.02 kB │ gzip:   0.61 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-popper.sobf68Cz.css          2.14 kB │ gzip:   0.52 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-image-viewer.BHVceWjq.css    2.41 kB │ gzip:   0.75 kB
20.36 ℹ .nuxt/dist/client/_nuxt/confirm.D9ge5ot8.css            2.80 kB │ gzip:   0.74 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-radio-button.PgXhEoSY.css    3.19 kB │ gzip:   0.75 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-dialog.CXkjZu61.css          3.41 kB │ gzip:   0.95 kB
20.36 ℹ .nuxt/dist/client/_nuxt/ListBarRel.DgBGOZR3.css         3.99 kB │ gzip:   0.79 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-message-box.PczXu_VF.css     4.58 kB │ gzip:   1.14 kB
20.36 ℹ .nuxt/dist/client/_nuxt/ListBanner.Ds1TD6ii.css         5.11 kB │ gzip:   1.26 kB
20.36 ℹ .nuxt/dist/client/_nuxt/useHttp.CDjk9HUd.css            5.78 kB │ gzip:   1.36 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-tag.GlP_X63n.css             5.93 kB │ gzip:   0.89 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-pagination.CJ3G0Bjy.css      6.17 kB │ gzip:   1.11 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-checkbox.D-TbOrpm.css        6.45 kB │ gzip:   1.19 kB
20.36 ℹ .nuxt/dist/client/_nuxt/el-backtop.Cue9fCs-.css         7.52 kB │ gzip:   1.79 kB
20.37 ℹ .nuxt/dist/client/_nuxt/el-select.KzNMtAz2.css          9.08 kB │ gzip:   1.94 kB
20.37 ℹ .nuxt/dist/client/_nuxt/_id_.DdocyJuB.css              10.10 kB │ gzip:   2.06 kB
20.37 ℹ .nuxt/dist/client/_nuxt/el-input.BBHsZF-x.css          10.22 kB │ gzip:   1.71 kB
20.37 ℹ .nuxt/dist/client/_nuxt/el-menu.CLA52Vu_.css           10.39 kB │ gzip:   1.80 kB
20.37 ℹ .nuxt/dist/client/_nuxt/el-radio-group.B4cM7-ed.css    13.45 kB │ gzip:   2.46 kB
20.37 ℹ .nuxt/dist/client/_nuxt/el-table.g_iKnzgO.css          17.94 kB │ gzip:   2.83 kB
20.37 ℹ .nuxt/dist/client/_nuxt/el-tab-pane.DuAmBtPF.css       21.01 kB │ gzip:   2.95 kB
20.37 ℹ .nuxt/dist/client/_nuxt/index.C_46lTKJ.css             23.25 kB │ gzip:   4.33 kB
20.37 ℹ .nuxt/dist/client/_nuxt/el-date-picker.D2oHYwKo.css    30.87 kB │ gzip:   5.03 kB
20.37 ℹ .nuxt/dist/client/_nuxt/PageDetail.B-J5wrFk.css        49.27 kB │ gzip:   7.44 kB
20.37 ℹ .nuxt/dist/client/_nuxt/entry.CVHZYIvI.css             64.04 kB │ gzip:   8.10 kB
20.37 ℹ .nuxt/dist/client/_nuxt/l0sNRNKZ.js                     0.00 kB │ gzip:   0.02 kB
20.37 ℹ .nuxt/dist/client/_nuxt/DCTLXrZ8.js                     0.05 kB │ gzip:   0.07 kB
20.37 ℹ .nuxt/dist/client/_nuxt/BEO0b3Gr.js                     0.17 kB │ gzip:   0.15 kB
20.37 ℹ .nuxt/dist/client/_nuxt/Cpj98o6Y.js                     0.24 kB │ gzip:   0.18 kB
20.37 ℹ .nuxt/dist/client/_nuxt/iIXv0Le3.js                     0.37 kB │ gzip:   0.29 kB
20.37 ℹ .nuxt/dist/client/_nuxt/BWF8f4aH.js                     0.42 kB │ gzip:   0.29 kB
20.37 ℹ .nuxt/dist/client/_nuxt/z5LSP2AF.js                     0.46 kB │ gzip:   0.29 kB
20.37 ℹ .nuxt/dist/client/_nuxt/bgu2hiAw.js                     0.48 kB │ gzip:   0.31 kB
20.37 ℹ .nuxt/dist/client/_nuxt/lJSBz5C3.js                     0.51 kB │ gzip:   0.34 kB
20.37 ℹ .nuxt/dist/client/_nuxt/F6dbgdvr.js                     0.59 kB │ gzip:   0.36 kB
20.37 ℹ .nuxt/dist/client/_nuxt/DR-n52Dz.js                     0.71 kB │ gzip:   0.42 kB
20.37 ℹ .nuxt/dist/client/_nuxt/G5myKxkO.js                     0.77 kB │ gzip:   0.48 kB
20.37 ℹ .nuxt/dist/client/_nuxt/Caxe75RP.js                     0.82 kB │ gzip:   0.45 kB
20.38 ℹ .nuxt/dist/client/_nuxt/BsB42Txd.js                     0.84 kB │ gzip:   0.46 kB
20.38 ℹ .nuxt/dist/client/_nuxt/nkjrUMQ-.js                     0.84 kB │ gzip:   0.50 kB
20.38 ℹ .nuxt/dist/client/_nuxt/Du8a8j0c.js                     1.18 kB │ gzip:   0.62 kB
20.38 ℹ .nuxt/dist/client/_nuxt/B04ax8kG.js                     1.25 kB │ gzip:   0.64 kB
20.38 ℹ .nuxt/dist/client/_nuxt/C91YMW1C.js                     1.28 kB │ gzip:   0.59 kB
20.38 ℹ .nuxt/dist/client/_nuxt/DtkHNRz9.js                     1.28 kB │ gzip:   0.58 kB
20.38 ℹ .nuxt/dist/client/_nuxt/C0XTv3Q6.js                     1.43 kB │ gzip:   0.73 kB
20.38 ℹ .nuxt/dist/client/_nuxt/CuH0wU91.js                     1.45 kB │ gzip:   0.70 kB
20.38 ℹ .nuxt/dist/client/_nuxt/n2v4I5v_.js                     1.46 kB │ gzip:   0.71 kB
20.38 ℹ .nuxt/dist/client/_nuxt/By0ZdkkG.js                     1.46 kB │ gzip:   0.71 kB
20.38 ℹ .nuxt/dist/client/_nuxt/By0Uf-Ku.js                     1.50 kB │ gzip:   0.81 kB
20.38 ℹ .nuxt/dist/client/_nuxt/DDURpbQN.js                     1.65 kB │ gzip:   0.77 kB
20.38 ℹ .nuxt/dist/client/_nuxt/Bl28Cdpp.js                     1.65 kB │ gzip:   0.88 kB
20.38 ℹ .nuxt/dist/client/_nuxt/BbeF14mf.js                     1.65 kB │ gzip:   0.86 kB
20.38 ℹ .nuxt/dist/client/_nuxt/y_SyG7B_.js                     1.72 kB │ gzip:   0.89 kB
20.38 ℹ .nuxt/dist/client/_nuxt/BVuEJlY5.js                     1.73 kB │ gzip:   0.92 kB
20.38 ℹ .nuxt/dist/client/_nuxt/BbekX-1q.js                     1.74 kB │ gzip:   0.92 kB
20.38 ℹ .nuxt/dist/client/_nuxt/Dy-qO6Sf.js                     1.86 kB │ gzip:   0.97 kB
20.38 ℹ .nuxt/dist/client/_nuxt/CXBYES-l.js                     1.86 kB │ gzip:   0.97 kB
20.38 ℹ .nuxt/dist/client/_nuxt/CC4GkasN.js                     1.86 kB │ gzip:   0.97 kB
20.38 ℹ .nuxt/dist/client/_nuxt/s0k2uz2B.js                     1.86 kB │ gzip:   0.97 kB
20.38 ℹ .nuxt/dist/client/_nuxt/B2qCgQWu.js                     2.44 kB │ gzip:   1.22 kB
20.38 ℹ .nuxt/dist/client/_nuxt/BWYCkaZh.js                     2.79 kB │ gzip:   1.32 kB
20.38 ℹ .nuxt/dist/client/_nuxt/BVKt7u4P.js                     3.03 kB │ gzip:   1.25 kB
20.38 ℹ .nuxt/dist/client/_nuxt/BjLe2tSL.js                     3.19 kB │ gzip:   1.37 kB
20.38 ℹ .nuxt/dist/client/_nuxt/JeBo1flO.js                     3.35 kB │ gzip:   1.54 kB
20.38 ℹ .nuxt/dist/client/_nuxt/6Ia8OEkr.js                     3.37 kB │ gzip:   1.37 kB
20.38 ℹ .nuxt/dist/client/_nuxt/DCTds6qg.js                     3.44 kB │ gzip:   1.58 kB
20.38 ℹ .nuxt/dist/client/_nuxt/kOqHy0w9.js                     3.45 kB │ gzip:   1.67 kB
20.38 ℹ .nuxt/dist/client/_nuxt/Dv03-ZOE.js                     3.46 kB │ gzip:   1.45 kB
20.38 ℹ .nuxt/dist/client/_nuxt/C2d3U6D3.js                     3.52 kB │ gzip:   1.67 kB
20.38 ℹ .nuxt/dist/client/_nuxt/CsNGwQhZ.js                     3.66 kB │ gzip:   1.81 kB
20.38 ℹ .nuxt/dist/client/_nuxt/3TjIgkgQ.js                     3.66 kB │ gzip:   1.61 kB
20.38 ℹ .nuxt/dist/client/_nuxt/CwDOl493.js                     3.67 kB │ gzip:   1.84 kB
20.38 ℹ .nuxt/dist/client/_nuxt/D6Z5X2BK.js                     3.92 kB │ gzip:   1.59 kB
20.38 ℹ .nuxt/dist/client/_nuxt/KQjy6E6E.js                     4.21 kB │ gzip:   1.82 kB
20.38 ℹ .nuxt/dist/client/_nuxt/DN5q9QjN.js                     4.33 kB │ gzip:   1.80 kB
20.39 ℹ .nuxt/dist/client/_nuxt/D4zIAoYn.js                     4.63 kB │ gzip:   1.88 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CpYnP5gZ.js                     5.07 kB │ gzip:   1.91 kB
20.39 ℹ .nuxt/dist/client/_nuxt/OIHmTokI.js                     5.13 kB │ gzip:   2.35 kB
20.39 ℹ .nuxt/dist/client/_nuxt/DGq1B1MC.js                     5.23 kB │ gzip:   2.18 kB
20.39 ℹ .nuxt/dist/client/_nuxt/Dk6myNLz.js                     5.44 kB │ gzip:   1.79 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CIyS6Pyc.js                     5.67 kB │ gzip:   2.20 kB
20.39 ℹ .nuxt/dist/client/_nuxt/Dd9djter.js                     5.69 kB │ gzip:   2.54 kB
20.39 ℹ .nuxt/dist/client/_nuxt/DJX4E-ZP.js                     5.81 kB │ gzip:   2.27 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CxVqM05Q.js                     6.16 kB │ gzip:   2.38 kB
20.39 ℹ .nuxt/dist/client/_nuxt/43sDDfL_.js                     6.37 kB │ gzip:   2.57 kB
20.39 ℹ .nuxt/dist/client/_nuxt/BFarsk0P.js                     6.57 kB │ gzip:   2.65 kB
20.39 ℹ .nuxt/dist/client/_nuxt/eHWzf0yP.js                     7.07 kB │ gzip:   2.49 kB
20.39 ℹ .nuxt/dist/client/_nuxt/BxAkRbs8.js                     7.19 kB │ gzip:   3.03 kB
20.39 ℹ .nuxt/dist/client/_nuxt/C9No7h_6.js                     8.48 kB │ gzip:   3.61 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CdNVQEwC.js                     9.25 kB │ gzip:   3.12 kB
20.39 ℹ .nuxt/dist/client/_nuxt/DzdI-BD1.js                     9.69 kB │ gzip:   4.07 kB
20.39 ℹ .nuxt/dist/client/_nuxt/Bl12F39q.js                     9.90 kB │ gzip:   3.95 kB
20.39 ℹ .nuxt/dist/client/_nuxt/BatkJHly.js                    10.25 kB │ gzip:   3.40 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CV0kSq6B.js                    10.52 kB │ gzip:   3.15 kB
20.39 ℹ .nuxt/dist/client/_nuxt/asu8dQb7.js                    10.73 kB │ gzip:   4.09 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CGkOaA9B.js                    11.50 kB │ gzip:   3.94 kB
20.39 ℹ .nuxt/dist/client/_nuxt/hgZF-18J.js                    11.68 kB │ gzip:   4.75 kB
20.39 ℹ .nuxt/dist/client/_nuxt/DZWcN5nl.js                    11.88 kB │ gzip:   4.45 kB
20.39 ℹ .nuxt/dist/client/_nuxt/C2lgZBOd.js                    16.37 kB │ gzip:   5.73 kB
20.39 ℹ .nuxt/dist/client/_nuxt/B-dIp58s.js                    18.80 kB │ gzip:   6.85 kB
20.39 ℹ .nuxt/dist/client/_nuxt/DMlUsDcr.js                    21.98 kB │ gzip:   7.77 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CLbkPzJj.js                    26.50 kB │ gzip:   9.11 kB
20.39 ℹ .nuxt/dist/client/_nuxt/BMRk1wvD.js                    31.34 kB │ gzip:   8.53 kB
20.39 ℹ .nuxt/dist/client/_nuxt/kRiViqyI.js                    34.45 kB │ gzip:  12.23 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CQc6rj5q.js                    36.05 kB │ gzip:  14.41 kB
20.39 ℹ .nuxt/dist/client/_nuxt/_dODPuuP.js                    39.89 kB │ gzip:  14.40 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CrdYwOV5.js                    50.89 kB │ gzip:  20.30 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CGOUYR33.js                    70.65 kB │ gzip:  24.21 kB
20.39 ℹ .nuxt/dist/client/_nuxt/CDQPt1N5.js                    77.66 kB │ gzip:  24.78 kB
20.39 ℹ .nuxt/dist/client/_nuxt/pRvX6n8n.js                   264.86 kB │ gzip:  94.57 kB
20.39 ℹ .nuxt/dist/client/_nuxt/kGoe96JU.js                   287.85 kB │ gzip:  80.27 kB
20.39 ℹ .nuxt/dist/client/_nuxt/hHr75aJa.js                   931.12 kB │ gzip: 308.44 kB
20.39 ℹ ✓ built in 16.18s
20.39 ✔ Client built in 16197ms
20.40 ℹ Building server...
20.40 ℹ vite v5.2.11 building SSR bundle for production...
20.43 ℹ transforming...
29.24 components/account/contribute/EditPage.vue (302:0): Use of eval in "components/account/contribute/EditPage.vue" is strongly discouraged as it poses security risks and may cause issues with minification.
29.24 components/account/contribute/EditPage.vue (317:0): Use of eval in "components/account/contribute/EditPage.vue" is strongly discouraged as it poses security risks and may cause issues with minification.
30.63 ℹ ✓ 1073 modules transformed.
30.98 ℹ rendering chunks...
31.98 ℹ .nuxt/dist/server/_nuxt/Text-styles.DzWs7gog.mjs                  0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/home-styles.BbXaY9PB.mjs                  0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/index-styles.CaUPC4ng.mjs                 0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/app-styles.2CYI2SVW.mjs                   0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/Album-styles.BtcjvvPX.mjs                 0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/Image-styles.D6Tf8kCJ.mjs                 0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/Attach-styles.DsncZSEb.mjs                0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/Editor-styles.fjZVIfXR.mjs                0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/Avatar-styles.CzSCeJg7.mjs                0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/StepCheck-styles.WYi6otwC.mjs             0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/HomeSlide-styles.SSWZ2UUu.mjs             0.08 kB
31.98 ℹ .nuxt/dist/server/_nuxt/StepUpload-styles.CeoWHj-P.mjs            0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/StepResult-styles.7K1GgK_f.mjs            0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/ListBanner-styles.D04n-kWe.mjs            0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/PageHeader-styles.BJYoomI1.mjs            0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/PageFooter-styles.BYsQniTB.mjs            0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/StepConfirm-styles.BIbJuh4B.mjs           0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/CommentPage-styles.yQ_Rz3Bf.mjs           0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/ConfirmPage-styles.zaKDZhb8.mjs           0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/StepProgress-styles.DxqtGTaw.mjs          0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/ListTextFocus-styles.LIVCU07i.mjs         0.09 kB
31.98 ℹ .nuxt/dist/server/_nuxt/Image-styles.DVHlFlpe.mjs                 0.15 kB
31.98 ℹ .nuxt/dist/server/_nuxt/Avatar-styles.9aA1qKhs.mjs                0.15 kB
31.98 ℹ .nuxt/dist/server/_nuxt/PageDetail-styles.DQlf_I8k.mjs            0.16 kB
31.98 ℹ .nuxt/dist/server/_nuxt/entry-styles.CvjGVlt0.mjs                 0.80 kB
31.98 ℹ .nuxt/dist/server/styles.mjs                                      5.87 kB
31.98 ℹ .nuxt/dist/server/_nuxt/el-tooltip-l0sNRNKZ.js                    0.05 kB │ map:   0.10 kB
31.99 ℹ .nuxt/dist/server/_nuxt/event-DSz0kuqc.js                         0.18 kB │ map:   0.44 kB
31.99 ℹ .nuxt/dist/server/_nuxt/raf-CQRaPAjg.js                           0.30 kB │ map:   0.62 kB
31.99 ℹ .nuxt/dist/server/_nuxt/aria-DJRDfGoO.js                          0.39 kB │ map:   0.86 kB
31.99 ℹ .nuxt/dist/server/_nuxt/index-Bi5IrkDU.js                         0.41 kB │ map:   0.87 kB
31.99 ℹ .nuxt/dist/server/_nuxt/entry-styles-7.mjs-dHo9mDYt.js            0.42 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/Editor-styles-1.mjs-BELj4I0X.js           0.49 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/entry-styles-12.mjs-Czt_vvCV.js           0.60 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/Text-styles-1.mjs-CroWfudO.js             0.69 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/home-styles-1.mjs-Ddldg4-P.js             0.83 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/useUser-Dr6ZlQV_.js                       0.83 kB │ map:   1.19 kB
31.99 ℹ .nuxt/dist/server/_nuxt/index-Dy_c0vyR.js                         1.01 kB │ map:   1.79 kB
31.99 ℹ .nuxt/dist/server/_nuxt/client-only-BlJ7If9L.js                   1.03 kB │ map:   4.41 kB
31.99 ℹ .nuxt/dist/server/_nuxt/StepConfirm-styles-1.mjs-C-3J5HKi.js      1.05 kB │ map:   0.12 kB
31.99 ℹ .nuxt/dist/server/_nuxt/index-DbpslDN0.js                         1.07 kB │ map:   2.03 kB
31.99 ℹ .nuxt/dist/server/_nuxt/ListBanner-styles-1.mjs-DgZi9usv.js       1.08 kB │ map:   0.12 kB
31.99 ℹ .nuxt/dist/server/_nuxt/entry-styles-2.mjs-nZJivhup.js            1.09 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/Image-styles-2.mjs-sUtEs35D.js            1.11 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/HomeSlide-styles-1.mjs-DJ2O7rDN.js        1.22 kB │ map:   0.12 kB
31.99 ℹ .nuxt/dist/server/_nuxt/Avatar-styles-2.mjs-Ca8JdEG6.js           1.28 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/index-yp6wRULw.js                         1.42 kB │ map:   6.19 kB
31.99 ℹ .nuxt/dist/server/_nuxt/PageFooter-styles-1.mjs-DsW4l7RZ.js       1.56 kB │ map:   0.12 kB
31.99 ℹ .nuxt/dist/server/_nuxt/entry-styles-10.mjs-CIPxgLLg.js           1.57 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/index-Cw_Mho0l.js                         1.62 kB │ map:   3.04 kB
31.99 ℹ .nuxt/dist/server/_nuxt/vnode-GLt1hIGM.js                         1.64 kB │ map:   5.05 kB
31.99 ℹ .nuxt/dist/server/_nuxt/_id_-C4R27T7p.js                          1.70 kB │ map:   0.51 kB
31.99 ℹ .nuxt/dist/server/_nuxt/index-styles-1.mjs-DKOU0jXv.js            1.88 kB │ map:   0.11 kB
31.99 ℹ .nuxt/dist/server/_nuxt/ListCategoryTop-DsfZQvpK.js               2.05 kB │ map:   1.51 kB
31.99 ℹ .nuxt/dist/server/_nuxt/Attach-styles-1.mjs-rEpAmMvr.js           2.06 kB │ map:   0.11 kB
32.00 ℹ .nuxt/dist/server/_nuxt/StepProgress-styles-1.mjs-DPkkpy_f.js     2.10 kB │ map:   0.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/ConfirmPage-styles-1.mjs-ctuUNxxg.js      2.15 kB │ map:   0.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/PageHeader-styles-1.mjs-Dnq7_hC6.js       2.18 kB │ map:   0.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/default-i1Yv1s7Y.js                       2.22 kB │ map:   0.49 kB
32.00 ℹ .nuxt/dist/server/_nuxt/ListTextFocus-styles-1.mjs-B82RyJQ6.js    2.23 kB │ map:   0.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/home-CcMGaJuX.js                          2.29 kB │ map:   1.67 kB
32.00 ℹ .nuxt/dist/server/_nuxt/Album-styles-1.mjs-CpTvCMkx.js            2.30 kB │ map:   0.11 kB
32.00 ℹ .nuxt/dist/server/_nuxt/scroll-JAOYLU_Q.js                        2.44 kB │ map:   5.36 kB
32.00 ℹ .nuxt/dist/server/_nuxt/useSite-Bj34OFio.js                       2.47 kB │ map:   4.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/StepUpload-styles-1.mjs-CXJFfqUK.js       2.56 kB │ map:   0.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/common-DFeB0oQr.js                        2.97 kB │ map:   5.14 kB
32.00 ℹ .nuxt/dist/server/_nuxt/StepCheck-styles-1.mjs-Bggek3tF.js        3.01 kB │ map:   0.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/StepResult-styles-1.mjs-Cx_heIja.js       3.36 kB │ map:   0.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/Image-styles-1.mjs-CGkfMCcT.js            3.39 kB │ map:   0.11 kB
32.00 ℹ .nuxt/dist/server/_nuxt/FormBox-CURreR-L.js                       3.41 kB │ map:   2.10 kB
32.00 ℹ .nuxt/dist/server/_nuxt/el-breadcrumb-item-8EMygkfz.js            3.72 kB │ map:   8.89 kB
32.00 ℹ .nuxt/dist/server/_nuxt/el-tag-CF-7v4-J.js                        3.84 kB │ map:   7.84 kB
32.00 ℹ .nuxt/dist/server/_nuxt/index-CynrJmxh.js                         3.97 kB │ map:   7.78 kB
32.00 ℹ .nuxt/dist/server/_nuxt/el-skeleton-item-Bd42K_dW.js              4.12 kB │ map:   9.47 kB
32.00 ℹ .nuxt/dist/server/_nuxt/CommentPage-styles-1.mjs-DgZpMwHN.js      4.19 kB │ map:   0.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/useHttp-Bk5qh6Ef.js                       4.79 kB │ map:   8.96 kB
32.00 ℹ .nuxt/dist/server/_nuxt/entry-styles-5.mjs-DhKAJIge.js            4.99 kB │ map:   0.11 kB
32.00 ℹ .nuxt/dist/server/_nuxt/_id_-C_Gz8XSv.js                          5.24 kB │ map:   1.49 kB
32.00 ℹ .nuxt/dist/server/_nuxt/_id_-ClMMnZIA.js                          5.24 kB │ map:   1.49 kB
32.00 ℹ .nuxt/dist/server/_nuxt/_id_-D-lnX8dQ.js                          5.25 kB │ map:   1.49 kB
32.00 ℹ .nuxt/dist/server/_nuxt/asyncData-CgXPX8tm.js                     5.31 kB │ map:  12.75 kB
32.00 ℹ .nuxt/dist/server/_nuxt/TabsLabel-Drr-HcYK.js                     6.58 kB │ map:   6.62 kB
32.00 ℹ .nuxt/dist/server/_nuxt/nuxt-link-C-C4y0is.js                     6.97 kB │ map:  15.28 kB
32.00 ℹ .nuxt/dist/server/_nuxt/PageDetail-Bf597FYP.js                    7.26 kB │ map:   7.48 kB
32.00 ℹ .nuxt/dist/server/_nuxt/focus-trap-Dy4J7W6r.js                    7.83 kB │ map:  20.08 kB
32.00 ℹ .nuxt/dist/server/_nuxt/entry-styles-8.mjs-B5ehEbQK.js            7.91 kB │ map:   0.11 kB
32.00 ℹ .nuxt/dist/server/_nuxt/index-DFmAqE9Y.js                         8.68 kB │ map:   2.30 kB
32.00 ℹ .nuxt/dist/server/_nuxt/index-CMyijTcy.js                         8.73 kB │ map:   2.32 kB
32.00 ℹ .nuxt/dist/server/_nuxt/index-Db3sqUeZ.js                         8.75 kB │ map:   2.33 kB
32.00 ℹ .nuxt/dist/server/_nuxt/_id_-CVQPzA1U.js                         11.24 kB │ map:   5.36 kB
32.00 ℹ .nuxt/dist/server/_nuxt/_id_-DVOxCXTv.js                         11.24 kB │ map:   5.39 kB
32.00 ℹ .nuxt/dist/server/_nuxt/_id_-BZ0KWoP7.js                         11.25 kB │ map:   5.37 kB
32.00 ℹ .nuxt/dist/server/_nuxt/_id_-1T-QPgFk.js                         11.25 kB │ map:   5.37 kB
32.00 ℹ .nuxt/dist/server/_nuxt/PageDetail-styles-2.mjs-qfjw9xoo.js      12.47 kB │ map:   0.12 kB
32.00 ℹ .nuxt/dist/server/_nuxt/index-B-X1tAMi.js                        12.70 kB │ map:   7.20 kB
32.00 ℹ .nuxt/dist/server/_nuxt/el-scrollbar-DS6VqMvH.js                 14.26 kB │ map:  28.36 kB
32.00 ℹ .nuxt/dist/server/_nuxt/entry-styles-4.mjs-CszY9eWJ.js           14.90 kB │ map:   0.11 kB
32.00 ℹ .nuxt/dist/server/_nuxt/entry-styles-9.mjs-DOetcsiF.js           15.55 kB │ map:   0.11 kB
32.00 ℹ .nuxt/dist/server/_nuxt/account-BgsG3dkg.js                      15.78 kB │ map:   5.94 kB
32.00 ℹ .nuxt/dist/server/_nuxt/index-BgJHZG6R.js                        15.84 kB │ map:  31.03 kB
32.00 ℹ .nuxt/dist/server/_nuxt/index-CHmpoT_4.js                        15.87 kB │ map:  32.46 kB
32.00 ℹ .nuxt/dist/server/_nuxt/ListTextFocus-Bmi4zp78.js                16.41 kB │ map:   8.99 kB
32.00 ℹ .nuxt/dist/server/_nuxt/index-_thPMHle.js                        18.21 kB │ map:   4.94 kB
32.01 ℹ .nuxt/dist/server/_nuxt/index-gV7oT5Qe.js                        19.43 kB │ map:   5.05 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-checkbox-CPEDt4mZ.js                  21.55 kB │ map:  44.42 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-image-viewer-DYz3OOwb.js              22.98 kB │ map:  44.54 kB
32.01 ℹ .nuxt/dist/server/_nuxt/password-SUU7p4qW.js                     23.49 kB │ map:   5.03 kB
32.01 ℹ .nuxt/dist/server/_nuxt/index-BqpLNH7p.js                        25.72 kB │ map:  46.98 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-pagination-D2InVKe7.js                26.80 kB │ map:  54.12 kB
32.01 ℹ .nuxt/dist/server/_nuxt/add-B1SCBUrS.js                          26.96 kB │ map:   4.93 kB
32.01 ℹ .nuxt/dist/server/_nuxt/index-Bj0fuNl3.js                        27.29 kB │ map:  49.41 kB
32.01 ℹ .nuxt/dist/server/_nuxt/confirm-DWEc0ZYc.js                      28.60 kB │ map:  29.38 kB
32.01 ℹ .nuxt/dist/server/_nuxt/index-Dg1aOqdQ.js                        29.63 kB │ map:   7.21 kB
32.01 ℹ .nuxt/dist/server/_nuxt/ListBanner-B4_32zYX.js                   29.99 kB │ map:  48.00 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-menu-item-DQMSSAhC.js                 30.69 kB │ map:  59.83 kB
32.01 ℹ .nuxt/dist/server/_nuxt/index-BCAz45T_.js                        31.04 kB │ map:   8.16 kB
32.01 ℹ .nuxt/dist/server/_nuxt/entry-styles-6.mjs-DbCFjkKD.js           31.07 kB │ map:   0.11 kB
32.01 ℹ .nuxt/dist/server/_nuxt/PageDetail-styles-1.mjs-D5osAnVy.js      37.27 kB │ map:   0.12 kB
32.01 ℹ .nuxt/dist/server/_nuxt/index-D4O25E5v.js                        37.91 kB │ map:   8.78 kB
32.01 ℹ .nuxt/dist/server/_nuxt/entry-styles-11.mjs-Bmy3A24t.js          38.79 kB │ map:   0.11 kB
32.01 ℹ .nuxt/dist/server/_nuxt/ListImgTop-DPFuMW7-.js                   41.03 kB │ map:   7.66 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-form-item-C9MFg0RF.js                 41.12 kB │ map:  80.61 kB
32.01 ℹ .nuxt/dist/server/_nuxt/result-iwCwdoI2.js                       41.42 kB │ map:   6.34 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-popper-D9qph5HV.js                    42.34 kB │ map:  93.42 kB
32.01 ℹ .nuxt/dist/server/_nuxt/ListBarRel-BzJu5H3Q.js                   42.47 kB │ map:  24.11 kB
32.01 ℹ .nuxt/dist/server/_nuxt/ListImgPage-PVBXiGL8.js                  43.27 kB │ map:   8.66 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-radio-group-Do39RT6u.js               49.21 kB │ map:  99.59 kB
32.01 ℹ .nuxt/dist/server/_nuxt/_id_-BHJ2XTcw.js                         51.02 kB │ map:  10.87 kB
32.01 ℹ .nuxt/dist/server/_nuxt/index-C1ZjvwLA.js                        51.43 kB │ map:  10.16 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-select-DitTK7v_.js                    52.50 kB │ map:  96.67 kB
32.01 ℹ .nuxt/dist/server/_nuxt/info-DvfcFNpt.js                         56.35 kB │ map:  15.71 kB
32.01 ℹ .nuxt/dist/server/_nuxt/login-uFAzFDwF.js                        57.65 kB │ map:  12.89 kB
32.01 ℹ .nuxt/dist/server/_nuxt/bind-Bab-Bipl.js                         63.53 kB │ map:   9.84 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-backtop-C9139dMO.js                   63.66 kB │ map:  50.64 kB
32.01 ℹ .nuxt/dist/server/_nuxt/repassword-CBfMreKA.js                   68.63 kB │ map:  12.73 kB
32.01 ℹ .nuxt/dist/server/_nuxt/entry-styles-3.mjs-BM5HL2Vy.js           71.85 kB │ map:   0.11 kB
32.01 ℹ .nuxt/dist/server/_nuxt/register-KqhKPFTK.js                     89.15 kB │ map:  16.15 kB
32.01 ℹ .nuxt/dist/server/_nuxt/index-C3D1NEly.js                       104.52 kB │ map: 106.68 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-table-column-Bndb-Z7Z.js             141.46 kB │ map: 269.97 kB
32.01 ℹ .nuxt/dist/server/_nuxt/el-date-picker-EoLl7e7K.js              153.24 kB │ map: 288.16 kB
32.01 ℹ .nuxt/dist/server/_nuxt/_id_-CDpfQ6-C.js                        154.06 kB │ map:  80.11 kB
32.01 ℹ .nuxt/dist/server/server.mjs                                    155.14 kB │ map: 653.41 kB
32.01 ℹ .nuxt/dist/server/_nuxt/entry-styles-1.mjs-CiMtnVEz.js          318.05 kB │ map:   0.11 kB
32.01 ℹ ✓ built in 11.62s
32.02 ✔ Server built in 11625ms
32.03 [nitro] ℹ Initializing prerenderer
40.06 [nitro] ℹ Prerendering 22 initial routes with crawler
40.08 [nitro]   ├─ / (4ms)
40.24 [nitro]   ├─ /404.html (114ms)
40.24 [nitro]   ├─ /200.html (107ms)
40.32 未登录，跳转到login页面 /payment/result
40.32 未登录，跳转到login页面 /account/balance
40.32 未登录，跳转到login页面 /account/point
40.32 未登录，跳转到login页面 /account/contribute
40.32 未登录，跳转到login页面 /account/recharge
40.32 未登录，跳转到login页面 /account
40.32 未登录，跳转到login页面 /account/recharge/add
40.32 未登录，跳转到login页面 /account/setting/bind
40.32 未登录，跳转到login页面 /account/setting/password
40.32 未登录，跳转到login页面 /payment/confirm
40.32 未登录，跳转到login页面 /account/setting/info
40.35 
40.35  WARN  [h3] Please prefer using message for longer error messages instead of statusMessage. In the future, statusMessage will be sanitized by default.
40.35 
40.36 
40.36  WARN  [h3] Please prefer using message for longer error messages instead of statusMessage. In the future, statusMessage will be sanitized by default.
40.36 
40.36 
40.36  WARN  [h3] Please prefer using message for longer error messages instead of statusMessage. In the future, statusMessage will be sanitized by default.
40.36 
40.37 [nitro]   ├─ /account (282ms)
40.37 [nitro]   ├─ /payment/result (277ms)
40.38 [nitro]   ├─ /account/recharge/add (281ms)
40.38 [nitro]   ├─ /account/setting/bind (281ms)
40.39 [nitro]   ├─ /account/balance (282ms)
40.39 [nitro]   ├─ /payment/confirm (280ms)
40.39 [nitro]   ├─ /account/point (280ms)
40.39 [nitro]   ├─ /account/contribute (281ms)
40.41 [nitro]   ├─ /account/setting/password (281ms)
40.43 [nitro]   ├─ /account/register (360ms)
40.43   │ └── Error: [500] 
40.44 [nitro]   ├─ /account/setting/info (282ms)
40.44 [nitro]   ├─ /account/recharge (280ms)
40.45 [nitro]   ├─ /account/repassword (384ms)
40.45   │ └── Error: [500] 
40.46 
40.46  WARN  [h3] Please prefer using message for longer error messages instead of statusMessage. In the future, statusMessage will be sanitized by default.
40.46 
40.46 
40.46  WARN  [h3] Please prefer using message for longer error messages instead of statusMessage. In the future, statusMessage will be sanitized by default.
40.46 
40.47 
40.47  WARN  [h3] Please prefer using message for longer error messages instead of statusMessage. In the future, statusMessage will be sanitized by default.
40.47 
40.50 [nitro]   ├─ /account/login (430ms)
40.50   │ └── Error: [500] 
40.56 [nitro]   ├─ /data-org/import (492ms)
40.56   │ └── Error: [500] 
40.57 [nitro]   ├─ /news (503ms)
40.57   │ └── Error: [500] 
40.59 [nitro]   ├─ /down (518ms)
40.59   │ └── Error: [500] 
40.63 [nitro]   ├─ /photo (556ms)
40.63   │ └── Error: [500] 
40.63 [nitro]   ├─ /video (562ms)
40.63   │ └── Error: [500] 
40.63 [nitro] 
40.63 Errors prerendering:
40.63 [nitro]   ├─ /account/register (360ms)
40.63   │ └── Error: [500] 
40.63 [nitro]   ├─ /account/repassword (384ms)
40.63   │ └── Error: [500] 
40.63 [nitro]   ├─ /account/login (430ms)
40.63   │ └── Error: [500] 
40.63 [nitro]   ├─ /data-org/import (492ms)
40.63   │ └── Error: [500] 
40.63 [nitro]   ├─ /news (503ms)
40.63   │ └── Error: [500] 
40.63 [nitro]   ├─ /down (518ms)
40.63   │ └── Error: [500] 
40.63 [nitro]   ├─ /photo (556ms)
40.63   │ └── Error: [500] 
40.63 [nitro]   ├─ /video (562ms)
40.63   │ └── Error: [500] 
40.63 [nitro] 
40.64 
40.64  ERROR  Exiting due to prerender errors.
40.64 
40.64   at prerender (node_modules/nitropack/dist/chunks/prerender.mjs:218:11)
40.64   at async node_modules/nuxt/dist/index.mjs:3471:7
40.64   at async build (node_modules/nuxt/dist/index.mjs:5001:5)
40.64   at async Object.run (node_modules/nuxi/dist/chunks/build.mjs:95:5)
40.64   at async Object.run (node_modules/nuxi/dist/chunks/generate.mjs:56:5)
40.64   at async runCommand$1 (node_modules/nuxi/dist/shared/nuxi.9edf0930.mjs:1648:16)
40.64   at async runCommand$1 (node_modules/nuxi/dist/shared/nuxi.9edf0930.mjs:1639:11)
40.64   at async runMain$1 (node_modules/nuxi/dist/shared/nuxi.9edf0930.mjs:1777:7) 
40.64 
40.64 
40.64 
40.64  ERROR  Exiting due to prerender errors.
40.64 
------
failed to solve: process "/bin/sh -c npm run generate" did not complete successfully: exit code: 1
hongjy@ubuntu:~/dataorg$ 



## 问题分析
构建报错 `ERROR File is not defined`，且发生在 `vue-cropper.es.mjs` 中。
原因：`vue-cropper` 库直接引用了浏览器环境的 `File` 对象，而在 Nuxt 服务端渲染 (SSR) 或预渲染 (Prerender) 阶段，Node.js 环境中不存在 `File` 对象，导致构建崩溃。

## 解决方案
修改引用方式，将被 `vue-cropper` 相关的组件调用包裹在 `<ClientOnly>` 中，并结合 `defineAsyncComponent` 动态导入。

**涉及文件：**
1. `web/components/common/upload/Avatar.vue`
2. `web/components/common/upload/Image.vue`

**修改内容：**
1. 使用 `defineAsyncComponent` 动态导入组件。
2. 在模板中使用 `<ClientOnly>` 包裹组件，确保仅在客户端渲染。

```javascript
// script setup
import 'vue-cropper/dist/index.css'
const VueCropper = defineAsyncComponent(() => 
    import('vue-cropper').then(module => module.VueCropper)
)
```

```html
<!-- template -->
<ClientOnly>
    <vue-cropper ... />
</ClientOnly>
```

## 状态
**已修复** (v2)。
增加了 `<ClientOnly>` 标签以确保服务端渲染期间完全跳过该组件。