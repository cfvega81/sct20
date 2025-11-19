const fs = require('fs');
const path = require("path");
const HtmlWebpackPlugin = require("html-webpack-plugin");
const CopyWebpackPlugin = require("copy-webpack-plugin");
const MiniCssExtractPlugin = require("mini-css-extract-plugin");
const DuplicatePackageCheckerPlugin = require("duplicate-package-checker-webpack-plugin");
const project = require("./aurelia_project/aurelia.json");
const {
   AureliaPlugin,
   ModuleDependenciesPlugin,
} = require("aurelia-webpack-plugin");
const { BundleAnalyzerPlugin } = require("webpack-bundle-analyzer");
const { CleanWebpackPlugin } = require("clean-webpack-plugin");
const TsconfigPathsPlugin = require("tsconfig-paths-webpack-plugin");
const ESLintWebpackPlugin = require("eslint-webpack-plugin");

// config helpers:
const ensureArray = (config) =>
   (config && (Array.isArray(config) ? config : [config])) || [];
const when = (condition, config, negativeConfig) =>
   condition ? ensureArray(config) : ensureArray(negativeConfig);

// primary config:
const outDir = path.resolve(__dirname, project.platform.output);
const srcDir = path.resolve(__dirname, "src");
const baseUrl = "/";
const baseUrlProduction = "/src/";

const cssRules = [
   {
      loader: "css-loader",
   },
   {
      loader: "postcss-loader",
      options: {
         postcssOptions: {
            plugins: ["autoprefixer", "cssnano"],
         },
      },
   },
];

const sassRules = [
   {
      loader: "sass-loader",
      options: {
         sassOptions: {
            includePaths: ["node_modules"],
         },
      },
   },
];

const get_hwp_options = (production) => {
   let options = {
      title: "SCT 2.0",
      minify: production
         ? {
              removeComments: true,
              collapseWhitespace: true,
              // collapseInlineTagWhitespace: true,
              // collapseBooleanAttributes: true,
              // removeAttributeQuotes: true,
              // minifyCSS: true,
              // minifyJS: true,
              // removeScriptTypeAttributes: true,
              // removeStyleLinkTypeAttributes: true,
              // ignoreCustomFragments: [/\${.*?}/g]
           }
         : undefined,
      metadata: {
         // available in index.ejs //
         baseUrl: production ? baseUrlProduction : baseUrl,
      },
   };

   if (production) {
      options.templateContent = ({ htmlWebpackPlugin }) => {
         return ``;
      };
      options.filename = "index.config";
   } else {
      options.template = "index.ejs";
   }

   console.log(options);

   return options;
};

module.exports = ({ production }, { analyze, hmr, port, host }) => ({
   resolve: {
      extensions: [".ts", ".js"],
      modules: [srcDir, "node_modules"],
      plugins: [
         new TsconfigPathsPlugin({
            configFile: "./tsconfig.json",
         }),
      ],

      alias: {
         "aurelia-binding": path.resolve(
            __dirname,
            "node_modules/aurelia-binding"
         ),
         config: path.resolve(__dirname, "config"),
         models: path.resolve(__dirname, "src/models"),
         components: path.resolve(__dirname, "src/components"),
         contracts: path.resolve(__dirname, "src/contracts"),
         helps: path.resolve(__dirname, "src/helps"),
         services: path.resolve(__dirname, "src/services"),
         helpers: path.resolve(__dirname, "src/pages/helpers"),
         search: path.resolve(__dirname, "src/pages/search"),
         data: path.resolve(__dirname, "src/data"),
      },
   },
   entry: {
      app: ["aurelia-bootstrapper"],
   },
   mode: production ? "production" : "development",
   output: {
      path: outDir,
      publicPath: production ? baseUrlProduction : baseUrl,
      filename: production
         ? "[name].[chunkhash].bundle.js"
         : "[name].[fullhash].bundle.js",
      sourceMapFilename: production
         ? "[name].[chunkhash].bundle.map"
         : "[name].[hash].bundle.map",
      chunkFilename: production
         ? "[name].[chunkhash].chunk.js"
         : "[name].[fullhash].chunk.js",
   },
   optimization: {
      runtimeChunk: true,
      moduleIds: "deterministic",
      splitChunks: {
         hidePathInfo: true, // prevents the path from being used in the filename when using maxSize
         chunks: "initial",

         maxSize: 200000, // splits chunks if bigger than 200k, adjust as required (maxSize added in webpack v4.15)

         cacheGroups: {
            default: false,

            // This is the HTTP/1.1 optimized cacheGroup configuration.
            vendors: {
               // picks up everything from node_modules as long as the sum of node modules is larger than minSize
               test: /[\\/]node_modules[\\/]/,
               name: "vendors",
               priority: 19,
               enforce: true, // causes maxInitialRequests to be ignored, minSize still respected if specified in cacheGroup
               minSize: 30000, // use the default minSize
            },
            vendorsAsync: {
               // vendors async chunk, remaining asynchronously used node modules as single chunk file
               test: /[\\/]node_modules[\\/]/,
               name: "vendors.async",
               chunks: "async",
               priority: 9,
               reuseExistingChunk: true,
               minSize: 10000, // use smaller minSize to avoid too much potential bundle bloat due to module duplication.
            },
            commonsAsync: {
               // commons async chunk, remaining asynchronously used modules as single chunk file
               name: "commons.async",
               minChunks: 2, // Minimum number of chunks that must share a module before splitting
               chunks: "async",
               priority: 0,
               reuseExistingChunk: true,
               minSize: 10000, // use smaller minSize to avoid too much potential bundle bloat due to module duplication.
            },
         },
      },
   },
   performance: { hints: false },
   devServer: {
      // serve index.html for all 404 (required for push-state)
      historyApiFallback: true,
      open: project.platform.open,
      hot: hmr || project.platform.hmr,
      port: port || project.platform.port,
      https: {
         key: fs.readFileSync('C:\\OpenSSL\\web.key'),
         cert: fs.readFileSync('C:\\OpenSSL\\web.crt')
      },
      historyApiFallback: true,
      host: (() => {
         console.log("list-of-hosts:", host);
         return host || "sct20.alianza.net";
      })(),
   },
   /* CFV: le cambie undefined por 'nosources-source-map' */
   devtool: production ? "nosources-source-map" : "cheap-module-source-map",
   module: {
      rules: [
         // CSS required in JS/TS files should use the style-loader that auto-injects it into the website
         // only when the issuer is a .js/.ts file, so the loaders are not applied inside html templates
         {
            test: /\.css$/i,
            issuer: { not: [/\.html$/i] },
            use: [{ loader: MiniCssExtractPlugin.loader }, ...cssRules],
         },
         {
            test: /\.css$/i,
            issuer: /\.html$/i,
            // CSS required in templates cannot be extracted safely
            // because Aurelia would try to require it again in runtime
            use: cssRules,
         },
         {
            test: /\.scss$/,
            use: [
               { loader: MiniCssExtractPlugin.loader },
               ...cssRules,
               ...sassRules,
            ],
            issuer: /\.[tj]s$/i,
         },
         {
            test: /\.scss$/,
            use: [...cssRules, ...sassRules],
            issuer: /\.html?$/i,
         },
         // Skip minimize in production build to avoid complain on unescaped < such as
         // <span>${ c < 5 ? c : 'many' }</span>
         {
            test: /\.html$/i,
            loader: "html-loader",
            options: { minimize: false },
         },
         {
            test: /\.md$/,
            use: [{ loader: "html-loader" }, { loader: "markdown-loader" }],
         },
         { test: /\.ts$/, loader: "ts-loader" },
         // embed small images and fonts as Data Urls and larger ones as files:
         { test: /\.(png|svg|jpg|jpeg|gif)$/i, type: "asset" },
         {
            test: /\.(woff|woff2|ttf|eot|svg|otf)(\?v=[0-9]\.[0-9]\.[0-9])?$/i,
            type: "asset",
         },
         {
            test: /environment\.json$/i,
            use: [
               {
                  loader: "app-settings-loader",
                  options: { env: production ? "production" : "development" },
               },
            ],
         },
      ],
   },
   plugins: [
      new DuplicatePackageCheckerPlugin(),
      new AureliaPlugin(),
      new ESLintWebpackPlugin(),
      new ModuleDependenciesPlugin({
         "aurelia-testing": ["./compile-spy", "./view-spy"],
      }),
      new HtmlWebpackPlugin(get_hwp_options(production)),
      // ref: https://webpack.js.org/plugins/mini-css-extract-plugin/
      new MiniCssExtractPlugin({
         // updated to match the naming conventions for the js files
         filename: production
            ? "[name].[contenthash].bundle.css"
            : "[name].[fullhash].bundle.css",
         chunkFilename: production
            ? "[name].[contenthash].chunk.css"
            : "[name].[fullhash].chunk.css",
      }),
      new CopyWebpackPlugin({
         patterns: [
            { from: "static", to: outDir, globOptions: { ignore: [".*"] } },
         ],
      }), // ignore dot (hidden) files
      ...when(analyze, new BundleAnalyzerPlugin()),
      new CleanWebpackPlugin(),
   ],
});
