# مشروع عملي على Clean Architecture<br>و Micro Frontends

## وثيقة تصميم قبل ما نكتب أي feature

آخر تحديث: 17 ديسمبر 2026

---

### 1. الفكرة في سطرين

المشروع ده تمرين كامل على الحاجات اللي بتتسأل في الشغل الحقيقي: إزاي تقسّم الـ backend لطبقات ما تعرفش بعض، وإزاي تقسّم الـ frontend لتطبيقات صغيرة كل واحد بيتنشر لوحده، وإزاي توصّل الاتنين بخط أنابيب واحد ينشر تلقائيًا على تلات بيئات من غير ما تدفع مليم.

الشكل اللي اخترناه مش شكل جديد. هو نفس الشكل اللي شغال بالفعل في مشروع Room Booking بتاعك اللي منشور على Render و الـ pipeline بتاعه أخضر: أربع طبقات، مشروعين اختبار لكل API، Dockerfile واحد، deploy hooks، وملف `render.yaml`. الفرق إننا كررناه مرتين على دومين مختلف، وحطينا قدامه Angular workspace فيه shell و remoteين ومكتبة مشتركة.

### 2. اللي المستخدم بيشوفه

تلات شاشات بس، وده مقصود:

| الشاشة | مين اللي بيرسمها | بتتكلم مع مين |
| --- | --- | --- |
| `/` | الـ shell | مفيش، بتقرا الـ config بس |
| `/orders` | remote اسمه `remote-orders` | orders API |
| `/catalog` | remote اسمه `remote-catalog` | catalog API |

الـ shell عنده الـ header والـ nav والـ routing. أول ما تروح على `/orders`، الـ shell بيجيب ملف اسمه `remoteEntry.js` من موقع تاني خالص (موقع الـ remote)، وبيشغّل جواه تطبيق Angular كامل، وبيرجّعه مكانه أول ما تخرج من الشاشة. الـ remote مش عارف إنه جوه shell، والـ shell مش عارف إيه اللي جوه الـ remote.

الشاشتين بيستخدموا نفس الـ component بتاع الـ badge اللي بيوريك حالة الطلب أو حالة المخزون. نفس الملف، نفس الـ CSS، في تطبيقين مختلفين، وده أهم إثبات عملي على فايدة المكتبة المشتركة.

### 3. خريطة الفولدرات

```
shop-practice/
├── apps/
│   ├── api-orders/
│   │   ├── src/
│   │   │   ├── Orders.Domain/            entities + rules, no dependencies
│   │   │   ├── Orders.Application/       use cases, Result, interfaces
│   │   │   ├── Orders.Infrastructure/    EF Core + SQLite, repositories
│   │   │   └── Orders.Api/               endpoints, contracts, Program.cs
│   │   ├── tests/
│   │   │   ├── Orders.Application.Tests/ use cases against fakes
│   │   │   └── Orders.Api.Tests/         the real API in memory over HTTP
│   │   ├── Orders.slnx
│   │   └── Dockerfile
│   └── api-catalog/                      the same four layers, product domain
├── web/                                  one Angular workspace, one npm install
│   ├── projects/
│   │   ├── shell/                        the host app
│   │   ├── remote-orders/                micro frontend 1
│   │   ├── remote-catalog/               micro frontend 2
│   │   └── shared/                       the component library
│   ├── scripts/write-config.mjs          writes config.js + version.json per app
│   ├── scripts/write-remote-entry.mjs    writes remoteEntry.js after a build
│   ├── angular.json, tsconfig.json, package.json
├── shared/contracts/                     TypeScript DTOs both sides import
├── docs/design-ar.md                     this document
├── render.yaml                           15 services: 5 x 3 environments
├── Directory.Build.props                 build rules for every .NET project
├── .editorconfig
└── .github/workflows/pipeline.yml, rollback.yml
```

في تفصيلتين بيتلخبطوا مع الناس أول مرة:

- مفيش `src/` واحدة للـ backend كله. كل API مستقل بفولدره وبـ solution بتاعه (`Orders.slnx` و `Catalog.slnx`). لو حبيت تنقل API لمستودع تاني، بتنقل فولدر واحد ومش بتلمس حاجة.
- الـ `shared/contracts` بره `web/`. السبب إنها مش ملك الـ frontend ولا الـ backend، هي العقد بينهم، والاتنين بيقروا منها: الـ remotes عن طريق `@shop/contracts`، والـ C# بيعملها mirror في فولدر `Contracts` جوه كل API.

### 4. ليه API-ين مش واحد

ده أول سؤال بيتسأل، والإجابة مش "عشان الشكل يبان حلو".

**سبب 1: الحدود.** الطلبات (orders) والمخزون/المنتجات (catalog) حاجتين مختلفين في المعنى وفي المسؤولية. الـ catalog بيملك "إيه اللي بنبيعه وبكام"، والـ orders بيملك "مين طلب إيه وامتى وبأي سعر". لو حطيتهم في API واحد، هتلاقي نفسك بعد سنة عندك جدول Orders وجدول Products وكل واحد بيتعدل من مكان مختلف، ومفيش حد مسؤول عن حد.

**سبب 2: النشر المستقل.** لو عدّلت في الـ catalog ومحتاج تنشر، مش منطقي إنك تعيد نشر الطلبات معاه. في المشروع ده التغيير في `apps/api-catalog` بيعمل build و test و deploy للـ catalog API بس، والطلبات مابتتلمسش.

**سبب 3: حدود الفريق.** لما الفريق يكبر، واحد بيشتغل على الطلبات وواحد على الكتالوج. الفصل في الفولدرات والنشر بيخلي الحدود واضحة من غير اجتماعات.

**التكلفة، وبنقولها بصراحة:** مفيش transaction واحدة بين الاتنين. لو محتاج "خصم من المخزون + إنشاء طلب" في نفس اللحظة، ده مش بيحصل بـ transaction واحدة هنا، ولازم تصميم تاني (saga أو outbox). عشان كده في المشروع ده الطلب بيخزّن الـ SKU والسعر اللي اتقاله وقت الطلب، ومش بيسأل الـ catalog تاني: السعر اللي العميل وافق عليه مايتغيرش لو المنتج غيّر سعره بكرة. ده قرار تصميم مش نقص.

### 5. Clean Architecture: الطبقات الأربع

كل API فيه أربع طبقات، وكل طبقة مشروع .NET مستقل:

| الطبقة | فيها إيه | بتعتمد على |
| --- | --- | --- |
| Domain | `Order` و `OrderStatus`. كلاسات عادية بدون attributes ولا navigation properties | مفيش حاجة خالص |
| Application | use cases (`OrderService`)، `Result<T>`، interfaces زي `IOrderRepository`، والـ validation | Domain بس |
| Infrastructure | EF Core، SQLite، `OrdersDbContext`، الـ repositories | Application |
| Api | endpoints، الـ contracts اللي بتخرج على السلك، `Program.cs` | Application + Infrastructure |

الاعتماديات كلها بتتجه لجوه: Api يعرف Application، و Application يعرف Domain، و Domain مابيعرفش حد. الـ Infrastructure بتعمل implement للـ interfaces اللي الـ Application عرّفها، والـ Api هي اللي بتوصل الاتنين في `Program.cs` بسطرين.

النتيجة العملية: `OrderService` مابيعرفش إن فيه database أصلاً. عشان كده اختباره بياخد `FakeOrderRepository` وبيمشي في milliseconds، من غير SQLite ولا سيرفر ولا container.

**الـ Result بدل الـ exceptions.** لما البيانات تبقى غلط، ده مش bug، ده حالة متوقعة. الـ use case بيرجّع `Result<OrderDto>` فيه إما القيمة أو `Invalid` مع أسماء الحقول اللي فيها مشكلة، أو `NotFound`. الـ Api هي المكان الوحيد اللي بيحوّل الحالة دي لـ status code: `Invalid` بقت 400 مع problem details، و `NotFound` بقت 404. مفيش طبقة تحت الـ Api بتعرف حاجة عن HTTP.

**الاختبارات.** مشروعين لكل API:

- `*.Application.Tests`: قواعد الشغل لوحدها. مثال: السعر لازم يكون أكبر من صفر، الـ SKU بيتكتب بحروف كبيرة مهما كان اللي جاله، الإجمالي = الكمية × السعر.
- `*.Api.Tests`: الـ API الحقيقي شغال في الذاكرة (`WebApplicationFactory`) على ملف SQLite مؤقت. بيختبر `/health` و `/version` و إنشاء عنصر وظهوره في القائمة، وإن الطلب الغلط بيرجع 400 مع اسم الحقل.

الطبقتين دول هما اللي بيمنعوا التسريب: أي تعديل بيكسر قاعدة بيظهر في الاختبار قبل ما يوصل لـ Render.

### 6. المكتبة المشتركة: بتشتري إيه بالظبط

`web/projects/shared` فيها تلات حاجات:

| الحاجة | إيه هي | مين بيستخدمها |
| --- | --- | --- |
| `StatusBadge` | component صغير بياخد `label` و `tone` ويرسم الـ badge | الـ shell والـ remoteين |
| `PageHeader` | عنوان الشاشة + سطر شرح + الـ commit اللي البيلد جاي منه | الـ shell والـ remoteين |
| `describeProblem` | دالة بتحوّل أي خطأ HTTP لرسالة تتنشر + أخطاء الحقول | الـ remoteين |

**اللي بتشتريه:**

- تغيير واحد في شكل الـ badge بيوصل لكل الشاشات في نفس اللحظة، من غير ما تفتح تلات ملفات وتنسى واحد.
- نفس اللغة البصرية: "pending" أصفر في الطلبات و"low" أصفر في الكتالوج، لأن الـ tone هو اللي بيتحكم مش كل تطبيق بذوقه.
- عقد واحد للأخطاء: أي API بيرجع problem details، والـ helper واحد بيقراها، فمش هتلاقي شاشة بتقول "Error 400" وشاشة بتقول "Something went wrong".

**واللي مش بتشتريه، وده مهم:** المكتبة مش مكان لأي حاجة. الجدول بتاع الطلبات مش فيها، لأن شكل الجدول مرتبط بأعمدة الطلبات. الـ API client بتاع كل دومين مش فيها، لأن كل API ليه عنوانه. القاعدة اللي مشينا عليها: الحاجة تتحط في المكتبة لما تكون **شكلها واحد** في كل التطبيقات و**مالهاش رأي** في بيانات تطبيق معين. الـ badge بياخد label و tone، مش بياخد `OrderStatus`، وكل تطبيق هو اللي بيقرر إن `pending` = `warn` وإن `out` = `bad`. كده المكتبة تفضل قابلة لإعادة الاستخدام والتطبيقات تفضل مالكة معناها.

**إزاي بتتبني:** مفيش build منفصل ومفيش publish على npm. المكتبة source جوه الـ workspace، وكل تطبيق بيستوردها بـ `@shop/shared` عن طريق `paths` في `web/tsconfig.json`، فالكود بيتجمّع جوه bundle التطبيق اللي بيستخدمه. ده مناسب لمونوريبو صغير: تعدّل حاجة، تبني التطبيق، خلاص. لو بقيت مكتبة بينشرها فريق تاني، ساعتها بس تتحوّل لـ package بـ version و changelog.

عشان مفيش build منفصل، الـ spec بتاعها (اختبار الـ badge واختبار تحويل الأخطاء) بيشتغل جوه test run الـ `remote-orders`، وده مذكور صراحة في `angular.json`.

### 7. إزاي الـ shell بيحمّل remote في الـ runtime

ده الجزء اللي أكتر ناس بتتحير فيه، فخلينا نمشي على الخطوات بالترتيب. كل الخطوات دي حقيقية ومتحققة، ومشروحة بالكود في `web/projects/shell/src/app/federation/`.

**1. كل تطبيق بيبني نفسه عادي.** `ng build remote-orders` بيطلع `dist/remote-orders/browser` فيه `index.html` و`main-XXXX.js` (الاسم فيه hash بيتغير مع كل بيلد) و`styles-YYYY.css`.

**2. بعد البيلد، سكربت بيكتب ملف ثابت الاسم.** `scripts/write-remote-entry.mjs` بيقرا اسم `main-XXXX.js` من الناتج ويكتب جنبه `remoteEntry.js`. الملف ده صغير، وبيفهم منه حاجتين بس:

```js
export async function mount(host, props) {
  await import('./main-XXXX.js');
  const remote = window.__SHOP_REMOTES__?.['remote-orders'];
  return remote.mount(host, props);
}

export async function unmount() {
  return window.__SHOP_REMOTES__?.['remote-orders']?.unmount();
}
```

السبب في الملف الإضافي ده إن الـ shell محتاج **اسم ثابت** يضربه. لو استنى على `main-XXXX.js` كان لازم يعرف الـ hash، وده معناه إنه يتكتب في وقت البيلد، وده بيكسر فكرة "الـ shell مش عارف حاجة عن الـ remotes". كمان كده الـ hash بيفضل موجود، فالكاش بيشتغل صح والملف الجديد بيتحمّل بعد كل deploy.

**3. الـ remote بيسجّل نفسه.** في `main.ts` بتاع الـ remote:

```ts
window.__SHOP_REMOTES__ = {
  ...(window.__SHOP_REMOTES__ ?? {}),
  ['remote-orders']: { mount, unmount },
};

if (!window.__SHOP_HOST__) {
  bootstrapApplication(RemoteOrders, appConfig);
}
```

سطرين ورا بعض بيعملوا حاجتين: التطبيق بيسجّل دوال الـ mount، وبعدين بيسأل "أنا جوه shell ولا شغال لوحدي؟". لو لوحده (فتحت عنوانه مباشرة) بيقوم بنفسه كأي Angular app. لو جوه shell، الـ shell بيكون حاطط `__SHOP_HOST__ = true` قبل ما يستورد الملف، فالتطبيق بيسكت ويسيب الـ shell يشغّله.

**4. الـ shell بيستورد الملف وقت الحاجة.** `RemoteLoader` بيعمل:

```ts
const importAtRuntime = (url: string) => import(/* @vite-ignore */ url);
```

الـ URL جاي من `config.js` وقت التشغيل، والـ bundler متعرفش عليه، فبيسيبه import حقيقي في المتصفح. المتصفح بيعمل request لموقع الـ remote، والملف بيترجع كـ ES module. عشان الـ request ده cross-origin، كل static site في `render.yaml` بيبعت `Access-Control-Allow-Origin: *`. من غير الهيدر ده، الـ remote عمره ما هيتحمّل، والغلط بيبان في الـ console كـ CORS error مش كـ "مش لاقي الملف".

**5. الشاشة بتستدعي `mount`.** `RemoteHost` هو component عادي، والـ route بيقول له أي remote وأي props. أول ما يظهر بيعمل:

```ts
const entry = await this.loader.load(this.remote());
await entry.mount(this.slot().nativeElement, this.props());
```

**6. جوه الـ remote، `mount` بيعمل تطبيق Angular جديد.** مش `bootstrapApplication`، لأن ده بيرسم في `<body>` ومش بينفع جوه shell. اللي بيحصل:

```ts
const app = await createApplication({ providers: [...appConfig.providers, { provide: REMOTE_PROPS, useValue: props }] });
const component = createComponent(RemoteOrders, { environmentInjector: app.injector });
app.attachView(component.hostView);
app.tick();
host.replaceChildren(component.location.nativeElement);
```

يعني: application مستقلة، الـ injector بتاعها مستقل، والـ props (عنوان الـ API) بتتحقن في الجذر. الـ component بيتعمل، بيتعلّق بالـ application، بيتعمل له render، وبعدين الـ DOM بتاعه بيتحط جوه الـ slot. `unmount` بيعمل `app.destroy()` و بيفضّي الـ slot.

**7. الخروج من الشاشة بينضّف.** `RemoteHost.ngOnDestroy` بينادي `unmount`، فالـ application بتتدمر والـ DOM بيتشال. لو رجعت للشاشة تاني، الـ module محمّل في الكاش، فبيتعمل `mount` جديد على طول من غير ما ينزّل الملف تاني.

**8. الـ remote بيعرف يوريك الـ build بتاعه.** في `config.ts` بتاع كل remote:

```ts
const url = new URL('version.json', import.meta.url);
```

`import.meta.url` هو عنوان الملف نفسه على موقع الـ remote، فـ `version.json` بيتقرا من موقع الـ remote مش من الـ shell. ده اللي بيخلي الشاشة تقول لك أي بيلد من الـ remote شغال، وده اللي بيستعمله الـ pipeline في التحقق.

**التكلفة الحقيقية، وبصراحة:** كل remote بيشيل نسخته من Angular. حجم الـ remote الواحد حوالي 209 كيلوبايت خام (57 كيلوبايت gzip) في البيلد اللي عملناه هنا. يعني لو عندك عشرة remotes، الـ Angular هيتحمّل عشر مرات. الحل الكلاسيكي هو **Module Federation** الحقيقي (webpack) اللي بيشارك Angular كـ singleton بين كل التطبيقات. Angular 22 بيبني بـ esbuild، وملف `angular.json` هنا بيستعمل `@angular/build`، ومفيش webpack في الصورة، فالإضافة الشهيرة `@angular-architects/module-federation` مش متاحة من غير ما تغيّر أداة البيلد كلها.

اللي عملناه هو نفس فكرة **native federation**: ملف entry بـ ES modules + import وقت التشغيل. المكسب: بيشتغل مع الأدوات الحالية، وبدون أي dependency زيادة. الخسارة: مفيش مشاركة للـ runtime. لو المشروع كبر وبقى فيه خمس شاشات، ساعتها يستحق تدفع التكلفة وتتحول لـ Module Federation أو ترجع لـ single app فيه lazy modules. القرار ده بيتاخد بالحساب، مش بالذوق.

### 8. الـ Pipeline: إزاي الـ path filters بتقصّر الوقت

الملف `.github/workflows/pipeline.yml` بيبدأ بـ job اسمه `changes` بيقرأ `dorny/paths-filter` ويطلع شوية flags. كل job تاني بيقرأ الـ flags دي ويقرر يشتغل ولا يتخطى.

| اللي اتغير | اللي بيتبني | اللي بيتنشر |
| --- | --- | --- |
| `apps/api-orders/**` | orders API: build + مشروعي الاختبار | orders API بس |
| `apps/api-catalog/**` | catalog API: build + مشروعي الاختبار | catalog API بس |
| `web/**` | الـ workspace كله: shell + remoteين + المكتبة | التلات تطبيقات |
| `web/projects/shared/**` | الـ workspace كله | التلات تطبيقات |
| `shared/contracts/**` | الـ workspace كله | التلات تطبيقات |
| `Directory.Build.props` | الـ APIين | الـ APIين |

القاعدة اللي بنمشي عليها: **الحاجة اللي بتتغيّر بتعمل rebuild لكل حاجة بتعتمد عليها.** الـ shared library والـ contracts بيدخلوا في build التلات تطبيقات، لأن التلاتة بيستوردوهم. الـ `Directory.Build.props` فيه قواعد البيلد لكل مشروع .NET، فتغييره معناه إن الاتنين لازم يتأكدوا إنهم لسه بيبنوا.

الـ job بتاع الويب واحد بيبني التلات تطبيقات، مش تلات jobs. السبب إن الـ workspace كله `npm ci` واحدة و tsconfig واحد، فتجزيئه هيدفع تمن الـ install تلات مرات من غير مكسب حقيقي. اللي بيوفّر فعلًا هو إن الـ job ده مايشتغلش أصلاً لما التغيير في `apps/`، وده اللي بيحصل.

الـ pipeline فيه كمان قاعدة صغيرة مهمة: tag أو تشغيل يدوي معناه "ابنِ وانشر كل حاجة"، لأن مفيش commit سابق يتقارن بيه، ولحظة الإصدار مش وقت تخمين.

### 9. البيئات التلاتة وبوابة الموافقة

خمس خدمات × تلات بيئات = خمساشر خدمة، كلهم في `render.yaml`:

| الخدمة | النوع | البيئات |
| --- | --- | --- |
| `api-orders-*` | Docker web service | testing / staging / production |
| `api-catalog-*` | Docker web service | testing / staging / production |
| `web-shell-*` | static site | testing / staging / production |
| `web-remote-orders-*` | static site | testing / staging / production |
| `web-remote-catalog-*` | static site | testing / staging / production |

كل static site بياخد عناوين اللي قبله من Render نفسه عن طريق `fromService`، فمفيش URL مكتوب بالإيد في مكانين. وكل static site بيبني التطبيق بتاعه بس: `npm ci && npm run build:shell` مثلاً.

**الترتيب:**

| الحدث | البيئة |
| --- | --- |
| pull request | build و test بس، مفيش نشر |
| merge على `develop` | testing |
| merge على `main` | staging |
| tag `v*` أو تشغيل يدوي على `main` | production، بعد موافقة |

**بوابة الـ production فيها حاجتين، مش حاجة:**

1. **Required reviewer** على GitHub Environment اسمه `production`. الـ job واقف مستني لحد ما توافق من واجهة GitHub. ده إعداد في المستودع، مش سطر في الـ workflow.
2. **فحص إن الـ commit على `main` فعلاً.** لأن الـ tag ممكن يتعمل من أي branch، والتشغيل اليدوي ممكن يبدأ من أي branch. الخطوة بتجيب `main` وتتأكد بـ `git merge-base --is-ancestor` إن الـ commit اللي بيتنشر موجود في تاريخ `main`. لو لأ، الـ job بيفشل قبل ما يبعت أي deploy hook.

**التحقق إن النشر حصل فعلاً:** بعد كل deploy، الـ pipeline بيقعد يسأل الخدمة نفسها "إنت شغال أي commit؟". الـ API عنده `/version` بيرجع `RENDER_GIT_COMMIT`، والـ static site عنده `version.json` بيتكتب وقت البيلد من نفس المتغير. الـ loop بيحاول 40 مرة (حوالي 13 دقيقة للـ API و10 للـ static)، لأن الـ free instance اللي نام بياخد وقت يصحى. لو الـ commit اللي رجع مش اللي إحنا بعتاه، الـ job بيفشل ويقول لك تشوف صفحة Deploys، بدل ما يقول "تم" وهو مش صحيح.

كل ده متحكم فيه بمفتاح واحد: المتغير `RENDER_DEPLOY_ENABLED`. طول ما هو مش `true`، الـ deploy jobs بتتخطى والـ pipeline بيفضل أخضر. ده مقصود: تقدر تدفع الكود قبل ما تظبط الخمساشر secret، من غير ما الـ pipeline يحمر.

### 10. حساب الـ free tier، بالأرقام

دي الحتة اللي لازم تتقرا مرتين، لأنها الحاجة الوحيدة اللي ممكن توقف المشروع في نص الشهر.

**اللي Render بتديه:** 750 Free instance hours لكل workspace في الشهر الميلادي، مشتركة بين **كل** الـ free web services. الساعات بتترجع 750 أول كل شهر، والباقي ما بيترحّلش. الخدمة اللي بتتوقف (spun down) مش بتستهلك ساعات. لو خلصت الـ 750، Render بتوقف **كل** الـ free web services في الـ workspace لحد أول الشهر اللي بعده. مش بتتحاسب فلوس، بس الخدمات بتقف.

**اللي عندنا:** ستة web services (orders و catalog × تلات بيئات). التسعة static sites مش web services ومش بتستهلك instance hours أصلاً.

**الحساب لو كلهم فضلوا صاحيين 24 ساعة:** الشهر ≈ 730 ساعة. ستة خدمات × 730 = **4,380 ساعة**، يعني حوالي **5.8 مرة** الميزانية. يعني مستحيل.

**الحساب الحقيقي:** Render بتوقف أي free web service بعد 15 دقيقة من غير أي traffic داخل. يعني اللي بيتحسب هو الوقت اللي الخدمة فيه صاحية فعلاً. الـ 750 ساعة على ستة خدمات = **125 ساعة لكل خدمة في الشهر**، يعني حوالي **4 ساعات في اليوم لكل خدمة** لو قسمناها بالتساوي.

مثال عملي: لو كل يوم بتفتح التلات بيئات وتشتغل على كل API ساعتين، ده 6 × 2 × 30 = **360 ساعة** في الشهر، يعني نص الميزانية وتحت. لو بقيت تشتغل كتير على بيئة واحدة بس، هتستهلك أقل بكتير.

**أسرع طريقة تحرق الـ 750 من غير ما تحس:** إنك تحط monitoring ping كل 5 دقايق على الستة خدمات. كل ping بيفضّل الخدمة صاحية، فكل خدمة هتشتغل 730 ساعة، والمجموع 4,380، وفي نص الشهر كل حاجة بتقف. نفس الكلام في أي tab مفتوح فيه auto-refresh. عشان كده مفيش uptime monitor في المشروع ده، ولو حبيت تضيف واحد، خليه على بيئة واحدة بس.

**لو وصلت للحد، بيحصل إيه بالظبط:** الـ APIs بتقف، والـ static sites بتفضل شغالة (مش بتستهلك ساعات). يعني الـ shell هيفتح، والـ remotes هتحمّل عادي، لكن الشاشة هتقول لك "Could not reach the API" لحد أول الشهر. الرسالة دي مكتوبة في `describeProblem` عشان الموقف ده بالظبط.

**حاجات تانية لازم تعرفها عن الـ free tier:**

- **الملفات المحلية بتضيع مع كل deploy.** الـ SQLite اللي بنستخدمه ملف على الديسك، فكل نشر بيمسح البيانات. للتمرين ده مش مشكلة: الشاشة بتبدأ فاضية وتبني من جديد. لو محتاج بيانات تفضل، لازم database حقيقية.
- **Free Postgres بتنتهي بعد 30 يوم من إنشائها.** عشان كده مش مستخدمينها. لو حبيت تجربها، اعرف إنها مؤقتة.
- **الـ static sites** مجانية وبتتحسب على الـ bandwidth والـ pipeline minutes المشتركة، مش على الـ instance hours.
- **GitHub Actions:** لو المستودع public، الـ standard runners مجانية بالكامل ومابتتحسبش على حصة الـ compute. لو private، كل run بيتحسب من حصة الـ compute الشهرية اللي خطتك بتديها. الـ pipeline هنا بياخد دقايق قليلة: build و test للـ API في حدود دقيقة أو دقيقتين، والـ workspace في حدود دقيقة ونص. النشر نفسه مش بيتحسب، لأنه مجرد curl على deploy hook ومتابعة.

### 11. اللي اتحقق منه واللي لأ

**اتحقق منه بالفعل، على الجهاز اللي كتب المشروع:**

| الحاجة | إزاي | النتيجة |
| --- | --- | --- |
| الـ Angular workspace بيتبني | `npm ci` ثم `npm run build` | التلات تطبيقات بنوا بنجاح: shell 230 كيلوبايت خام، كل remote 209 كيلوبايت |
| الاختبارات بتشتغل | `npm test` | 11 اختبار في 5 ملفات، كلهم نجحوا |
| الـ mount بتاع الـ remote | اختبار في jsdom | التطبيق بيرسم جوه element غريب، وبيتنضف عند الـ unmount |
| الـ shell بيحمّل remote فعلاً | Chrome headless على السيرفر المحلي | فتحنا `/orders` و `/catalog`، الـ shell جاب `remoteEntry.js` من origin تاني (بورت مختلف) والـ remote رسم شاشته كاملة |
| البيانات بتوصل من الـ API | سيرفر وهمي بيرجع JSON | الطلبات والمنتجات ظهرت في الجداول، والـ badge المشترك اشتغل في التطبيقين بتلات ألوان |
| `render.yaml` | فحص ضد `render.com/schema/render.yaml.json` بـ ajv | الملف valid، 15 خدمة، أسماء فريدة |
| الـ workflows | `actionlint` 1.7.12 مع `shellcheck` 0.10.0 | مفيش أي ملاحظة على الملفين |

**ما اتحققش، وبنقوله بصراحة:**

- **الـ .NET كله.** مفيش .NET SDK على الجهاز اللي كتب المشروع، فولا API اتعمل له compile ولا test. الكود مكتوب سطر بسطر على شكل مشروع Room Booking اللي شغال ومنشور، بنفس الـ csproj والـ analyzers والـ Dockerfile، بس ده تقليل مخاطر مش إثبات. أول حاجة تعملها: `dotnet build apps/api-orders/Orders.slnx -warnaserror` و `dotnet test` للاتنين. لو ظهر خطأ، أغلب الظن هيكون في تفاصيل صغيرة زي اسم أو تحذير analyzer، مش في الشكل.
- **النشر على Render نفسه.** مفيش حساب ولا blueprint اتعمل، فسطور `fromService` والـ headers والـ routes والـ deploy hooks متجربتش على Render الحقيقي. اللي اتأكدنا منه إن الملف مطابق للـ schema الرسمي.
- **الـ cross-origin على نطاقات Render.** اللي جربناه cross-origin بين بورتات على نفس الجهاز، وده نفس الميكانيزم، بس مش نفس الـ CDN. أول نشر هو الاختبار الحقيقي.
- **أرقام الـ free tier** جاية من صفحة Render الرسمية (`render.com/docs/free`)، مش من استخدام فعلي لحسابك.
- **`ng serve` للـ remotes.** ملف `remoteEntry.js` الموجود في `public/` مكتوب عشان يشتغل مع dev server (بيستورد `./main.js` من غير hash)، بس ماجربناهوش.

### 12. الخطوات الجاية، بالترتيب

1. **اقرا الوثيقة دي ووافق على الشكل.** لو عايز تغيّر حاجة (اسم الدومين، عدد الشاشات، طريقة الـ federation)، دلوقتي أرخص وقت.
2. **ابنِ الـ .NET محليًا.** `dotnet build` و `dotnet test` للـ APIين. لو فيه أخطاء، صلّحها قبل أي حاجة تانية.
3. **ارفع على GitHub.** أول push على `develop` هيشغّل الـ APIين والـ web (كله اتغير).
4. **اعمل الـ Blueprint في Render** من `render.yaml`، وبعدين انسخ الخمساشر deploy hook في secrets، وحط `RENDER_DEPLOY_ENABLED=true`، وأضف نفسك required reviewer على environment اسمه `production`.
5. **جرّب أول نشر على testing.** لو الـ verify loop فشل، شوف صفحة Deploys: أغلب الحالات بتكون إن الـ build لسه شغال أو إن اسم الخدمة اتغير لأن الاسم محجوز.
6. **بعد كده اكتب features حقيقية.** الشكل جاهز: أي feature جديدة في الطلبات بتلمس `apps/api-orders` و `web/projects/remote-orders`، وأي حاجة مشتركة بتروح `web/projects/shared`.

**قرارات مؤجلة، وبنسميها بدل ما نسكت عنها:** لو الشاشات بقت أكتر من تلاتة، الـ duplicate Angular هيبقى مكلف، وساعتها Module Federation الحقيقي يستحق. لو البيانات بقيت مهمة، SQLite مش هينفع والـ Postgres هي الخطوة. ولو الـ pipeline بقى طويل، الخطوة اللي بعدها مش تقسيم الـ jobs، هي cache للـ NuGet و npm، لأن التحميل هو الوقت الأكبر.
