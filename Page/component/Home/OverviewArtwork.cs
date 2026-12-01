using TCYM.UI.Elements.Svg;

namespace TCYM.UI.Example.Page.component.Home
{
    internal static class OverviewArtwork
    {
        internal static UISvg Preview(string key) =>
            Create("overview-preview-svg", "0 0 220 100", GetPreviewDrawing(key));

        internal static UISvg Search() =>
            Create("overview-search-svg", "0 0 24 24", """
                <circle cx="10.5" cy="10.5" r="5.5" fill="none" stroke="#626E88" stroke-width="1.8"/>
                <path d="m14.5 14.5 4.5 4.5" fill="none" stroke="#626E88" stroke-width="1.8" stroke-linecap="round"/>
                """);

        internal static UISvg Arrow() =>
            Create("overview-arrow-svg", "0 0 20 20", """
                <path d="M4 10h11m-4-4 4 4-4 4" fill="none" stroke="#536AD3" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/>
                """);

        internal static UISvg Hero() =>
            Create("overview-hero-svg", "0 0 344 160", """
                <path d="M28 126h278M36 94h275M44 62h274M55 30h270M68 22l-27 116m66-116L80 138m66-116-27 116m66-116-27 116m66-116-27 116m66-116-27 116m66-116-27 116" fill="none" stroke="#D3DBFA" stroke-width="1" stroke-linecap="round"/>
                <path d="M41 111v12m-6-6h12m257-86v14m-7-7h14M280 132v10m-5-5h10" fill="none" stroke="#8297EB" stroke-width="1.5" stroke-linecap="round"/>
                <circle cx="74" cy="35" r="2.5" fill="#8FA4F4"/>
                <circle cx="312" cy="81" r="2.5" fill="#78BEA7"/>
                <rect x="91" y="35" width="159" height="88" rx="13" fill="#C7D4F7"/>
                <rect x="85" y="27" width="159" height="88" rx="13" fill="#FBFCFF" stroke="#BAC8ED"/>
                <path d="M85 49h159" fill="none" stroke="#DCE4F9"/>
                <circle cx="98" cy="38" r="2.2" fill="#647BE2"/>
                <circle cx="105" cy="38" r="2.2" fill="#A2B5F4"/>
                <circle cx="112" cy="38" r="2.2" fill="#CFD9F8"/>
                <path d="M101 63h36m-36 8h24m-24 16h28m-28 8h40" fill="none" stroke="#A9B9E5" stroke-width="3" stroke-linecap="round"/>
                <rect x="152" y="59" width="75" height="42" rx="6" fill="#EDF2FF"/>
                <path d="M161 91h57m-57-12h57m-57-12h57" fill="none" stroke="#D7E2FC"/>
                <path d="m160 87 12-6 9 4 11-10 9 2 15-10" fill="none" stroke="#677FDF" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                <circle cx="216" cy="67" r="3" fill="#6280E7"/>
                <rect x="216" y="87" width="83" height="48" rx="10" fill="#C9D7FA"/>
                <rect x="211" y="81" width="83" height="48" rx="10" fill="#F0FAF5" stroke="#AED8C9"/>
                <rect x="221" y="91" width="34" height="15" rx="7" fill="#5EAD96"/>
                <circle cx="247" cy="98.5" r="5" fill="#FFFFFF"/>
                <path d="M266 96h17m-17 6h10m-44 15h45" fill="none" stroke="#93C7B5" stroke-width="2" stroke-linecap="round"/>
                <rect x="222" y="114" width="6" height="6" rx="1.5" fill="#7CC6AE"/>
                <rect x="61" y="84" width="56" height="41" rx="9" fill="#C8D5FA"/>
                <rect x="57" y="79" width="56" height="41" rx="9" fill="#F5F7FF" stroke="#BAC8ED"/>
                <rect x="69" y="100" width="7" height="10" rx="2" fill="#A5B8F6"/>
                <rect x="81" y="94" width="7" height="16" rx="2" fill="#7F97EC"/>
                <rect x="93" y="88" width="7" height="22" rx="2" fill="#546FDF"/>
                """);

        private static UISvg Create(string className, string viewBox, string drawing) => new()
        {
            ClassName = className,
            AutoPlay = false,
            // 首页缩放会移动同尺寸的 SVG，缓存的绘图会保留旧位置。
            RenderCacheEnabled = false,
            SvgContent = $"""
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="{viewBox}">
                    {drawing}
                </svg>
                """
        };

        private static string GetPreviewDrawing(string key) => key switch
        {
            "button" => """
                <rect x="45" y="35" width="66" height="29" rx="8" fill="#DCE3FA"/>
                <rect x="43" y="32" width="66" height="29" rx="8" fill="#566FE0"/>
                <rect x="119" y="32" width="60" height="29" rx="8" fill="#FFFFFF" stroke="#A9B8EC"/>
                <path d="M62 46.5h28m46 0h26" fill="none" stroke="#8BA0E9" stroke-width="3" stroke-linecap="round"/>
                <path d="M62 46.5h28" fill="none" stroke="#FFFFFF" stroke-width="3" stroke-linecap="round"/>
                <path d="m93 55 5 15 3-6 7-2z" fill="#FFFFFF" stroke="#344995" stroke-width="1.4" stroke-linejoin="round"/>
                """,
            "floatbutton" => """
                <rect x="57" y="19" width="104" height="60" rx="9" fill="#FFFFFF" stroke="#CDD8F7"/>
                <path d="M68 33h57m-57 9h43m-43 9h51" fill="none" stroke="#CFDAF9" stroke-width="3" stroke-linecap="round"/>
                <circle cx="148" cy="67" r="16" fill="#CBD7F7"/>
                <circle cx="147" cy="64" r="16" fill="#566FE0"/>
                <path d="M141 64h12m-6-6v12" fill="none" stroke="#FFFFFF" stroke-width="2" stroke-linecap="round"/>
                """,
            "icon" => """
                <rect x="51" y="32" width="36" height="36" rx="9" fill="#E1E7FD"/>
                <rect x="92" y="32" width="36" height="36" rx="9" fill="#FFFFFF" stroke="#D3DDF7"/>
                <rect x="133" y="32" width="36" height="36" rx="9" fill="#E1E7FD"/>
                <path d="m61 49 8-8 8 8-8 9zM105 44l10 13m0-13-10 13M144 53a7 7 0 1 1 12 0l-5 5z" fill="none" stroke="#566FE0" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                """,
            "label" => """
                <path d="m58 62 15-27 15 27m-25-9h20" fill="none" stroke="#5067D3" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
                <rect x="99" y="34" width="61" height="7" rx="3.5" fill="#899DE9"/>
                <rect x="99" y="47" width="54" height="4" rx="2" fill="#C1CDF5"/>
                <rect x="99" y="56" width="67" height="4" rx="2" fill="#C1CDF5"/>
                <rect x="99" y="65" width="38" height="4" rx="2" fill="#D5DEF8"/>
                """,
            "glass" => """
                <circle cx="86" cy="48" r="24" fill="#91A8F4"/>
                <circle cx="134" cy="59" r="22" fill="#A6D9C5"/>
                <rect x="71" y="27" width="78" height="47" rx="10" fill="#FFFFFF" fill-opacity=".65" stroke="#FFFFFF" stroke-width="1.5"/>
                <path d="M82 42h35m-35 9h44m-44 9h26" fill="none" stroke="#6278BE" stroke-width="2" stroke-linecap="round"/>
                """,
            "splitter" => """
                <rect x="48" y="22" width="124" height="56" rx="9" fill="#FFFFFF" stroke="#DAE0F8"/>
                <rect x="55" y="29" width="48" height="42" rx="5" fill="#DDE5FF"/>
                <rect x="113" y="29" width="52" height="42" rx="5" fill="#F0F3FE"/>
                <path d="M108 23v54m-2-31v8m4-8v8" fill="none" stroke="#8195EB" stroke-width="1.5" stroke-linecap="round"/>
                <path d="m100 46-4 4 4 4m16-8 4 4-4 4" fill="none" stroke="#5D77D9" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round"/>
                """,
            "anchor" => """
                <rect x="50" y="23" width="72" height="56" rx="7" fill="#FFFFFF" stroke="#D9D5F4"/>
                <path d="M60 34h42m-42 10h33m-33 10h44m-44 10h30" fill="none" stroke="#D1C9F4" stroke-width="3" stroke-linecap="round"/>
                <path d="M136 29v42" fill="none" stroke="#DAD2F3" stroke-width="2"/>
                <circle cx="136" cy="46" r="4" fill="#7C63CD"/>
                <path d="M146 32h22m-22 14h32m-32 14h19" fill="none" stroke="#A18DE2" stroke-width="3" stroke-linecap="round"/>
                """,
            "menu" => """
                <rect x="47" y="20" width="126" height="62" rx="8" fill="#FFFFFF" stroke="#DDD8F5"/>
                <rect x="54" y="27" width="45" height="48" rx="5" fill="#F1EDFA"/>
                <rect x="58" y="43" width="37" height="11" rx="3" fill="#DAD0FA"/>
                <path d="M68 35h19m-19 13h18m-18 14h15m29-27h45m-45 9h33m-33 13h43m-43 8h25" fill="none" stroke="#A494DB" stroke-width="2.2" stroke-linecap="round"/>
                <circle cx="62.5" cy="48.5" r="2" fill="#7962C6"/>
                """,
            "pagination" => """
                <rect x="44" y="38" width="23" height="23" rx="5" fill="#FFFFFF" stroke="#DCD5F5"/>
                <rect x="72" y="38" width="23" height="23" rx="5" fill="#8069D1"/>
                <rect x="100" y="38" width="23" height="23" rx="5" fill="#FFFFFF" stroke="#DCD5F5"/>
                <rect x="128" y="38" width="23" height="23" rx="5" fill="#FFFFFF" stroke="#DCD5F5"/>
                <rect x="156" y="38" width="23" height="23" rx="5" fill="#FFFFFF" stroke="#DCD5F5"/>
                <path d="m57 45-4 4.5 4 4.5M107 46q5-4 7 0t-7 7h8m20-7h7l-4 3q6 0 4 3t-7 1m31-8 4 4.5-4 4.5" fill="none" stroke="#8A74CD" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/>
                <path d="m81 47 3-2v9" fill="none" stroke="#FFFFFF" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round"/>
                """,
            "dropdown" => """
                <rect x="69" y="16" width="82" height="22" rx="5" fill="#E3DBFA" stroke="#D1C4F2"/>
                <path d="M80 27h30m22-2 4 4 4-4" fill="none" stroke="#8067CC" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                <rect x="69" y="43" width="82" height="41" rx="5" fill="#FFFFFF" stroke="#DCD4F2"/>
                <rect x="74" y="56" width="72" height="10" rx="3" fill="#F1ECFB"/>
                <path d="M81 50h41m-41 11h31m-31 11h35" fill="none" stroke="#AD9CDE" stroke-width="2" stroke-linecap="round"/>
                """,
            "tabs" => """
                <rect x="49" y="24" width="122" height="52" rx="8" fill="#FFFFFF" stroke="#DBD3F6"/>
                <path d="M49 43h122" fill="none" stroke="#E5DEF7"/>
                <path d="M59 34h16m12 0h16m13 0h15" fill="none" stroke="#A794DB" stroke-width="2.5" stroke-linecap="round"/>
                <path d="M58 43h19" fill="none" stroke="#8269D4" stroke-width="2.5" stroke-linecap="round"/>
                <path d="M60 55h65m-65 9h48" fill="none" stroke="#DAD2F1" stroke-width="3" stroke-linecap="round"/>
                """,
            "slider" => """
                <path d="M51 45h118" fill="none" stroke="#D4EBE5" stroke-width="7" stroke-linecap="round"/>
                <path d="M51 45h73" fill="none" stroke="#57AC96" stroke-width="7" stroke-linecap="round"/>
                <circle cx="124" cy="45" r="8" fill="#FFFFFF" stroke="#328D79" stroke-width="2"/>
                <path d="M51 60v5m29-5v5m30-5v5m29-5v5m30-5v5" fill="none" stroke="#9FC9BE" stroke-width="1.5" stroke-linecap="round"/>
                """,
            "select" => """
                <rect x="61" y="16" width="98" height="22" rx="5" fill="#FFFFFF" stroke="#79BFAF"/>
                <path d="M71 27h45m25-2 4 4 4-4" fill="none" stroke="#489B86" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                <rect x="61" y="42" width="98" height="41" rx="5" fill="#FFFFFF" stroke="#CDE6DF"/>
                <rect x="66" y="56" width="88" height="11" rx="3" fill="#E4F3EF"/>
                <path d="M72 50h35m-35 11h50m-50 12h41m30-13 2 2 4-4" fill="none" stroke="#77B9AA" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                """,
            "treeSelect" => """
                <rect x="64" y="13" width="93" height="20" rx="5" fill="#FFFFFF" stroke="#83C2B1"/>
                <rect x="70" y="18" width="44" height="10" rx="3" fill="#D9F0E9"/>
                <path d="M77 23h27m37-2 4 4 4-4" fill="none" stroke="#64A995" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>
                <rect x="64" y="38" width="93" height="46" rx="5" fill="#FFFFFF" stroke="#CDE7DD"/>
                <path d="M74 50v20h8m-8-10h8m8-14h33m-31 12h37m-37 13h33" fill="none" stroke="#8CC3B6" stroke-width="2" stroke-linecap="round"/>
                <rect x="84" y="56" width="5" height="5" rx="1" fill="#5CAB96"/>
                <rect x="84" y="69" width="5" height="5" rx="1" fill="#A3D1C4"/>
                """,
            "cascader" => """
                <rect x="50" y="15" width="83" height="20" rx="5" fill="#FFFFFF" stroke="#8BC6B5"/>
                <path d="M60 25h39m18 0 3 3 3-3" fill="none" stroke="#59A992" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                <rect x="50" y="40" width="120" height="43" rx="6" fill="#FFFFFF" stroke="#CDE6DF"/>
                <path d="M110 40v43" fill="none" stroke="#D4EBE4"/>
                <rect x="55" y="57" width="51" height="10" rx="3" fill="#DFF2EB"/>
                <path d="M60 50h27m-27 12h26m-26 12h23m16-15 3 3-3 3m20-15h31m-31 12h24m-24 12h29" fill="none" stroke="#83BFAE" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>
                """,
            "checkbox" => """
                <rect x="68" y="29" width="15" height="15" rx="4" fill="#439F8A"/>
                <rect x="68" y="55" width="15" height="15" rx="4" fill="#FFFFFF" stroke="#9DCBBD" stroke-width="1.5"/>
                <path d="m72 36 2 3 5-5" fill="none" stroke="#FFFFFF" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>
                <path d="M92 36.5h56m-56 26h45" fill="none" stroke="#99C8BA" stroke-width="3.5" stroke-linecap="round"/>
                """,
            "radio" => """
                <circle cx="75" cy="36" r="8" fill="#FFFFFF" stroke="#429F89" stroke-width="1.7"/>
                <circle cx="75" cy="36" r="4" fill="#429F89"/>
                <circle cx="75" cy="63" r="8" fill="#FFFFFF" stroke="#9AC9BB" stroke-width="1.7"/>
                <path d="M92 36h55m-55 27h43" fill="none" stroke="#99C8BA" stroke-width="3.5" stroke-linecap="round"/>
                """,
            "datepicker" => """
                <rect x="70" y="15" width="80" height="70" rx="8" fill="#FFFFFF" stroke="#B8DDCF"/>
                <path d="M70 34h80m-56-20v8m31-8v8" fill="none" stroke="#70BBA6" stroke-width="1.6" stroke-linecap="round"/>
                <path d="M83 29h31" fill="none" stroke="#76B9A6" stroke-width="2.4" stroke-linecap="round"/>
                <path d="M85 45h4m9 0h4m9 0h4m9 0h4m9 0h4m-56 13h4m9 0h4m22 0h4m9 0h4m-56 13h4m9 0h4m9 0h4m9 0h4m9 0h4" fill="none" stroke="#A9D0C4" stroke-width="2.4" stroke-linecap="round"/>
                <rect x="108" y="53" width="10" height="10" rx="2.5" fill="#57AB94"/>
                """,
            "timePicker" => """
                <circle cx="92" cy="50" r="26" fill="#FFFFFF" stroke="#9DCEBF" stroke-width="1.5"/>
                <path d="M92 29v4m0 34v4M71 50h4m34 0h4m-13-8-8 8v12" fill="none" stroke="#519D89" stroke-width="2" stroke-linecap="round"/>
                <circle cx="92" cy="50" r="3" fill="#519D89"/>
                <rect x="124" y="39" width="36" height="22" rx="5" fill="#E0F2EB"/>
                <path d="M131 47h7m-7 5h7m8-5h7m-7 5h7" fill="none" stroke="#68AB99" stroke-width="1.8" stroke-linecap="round"/>
                """,
            "colorPicker" => """
                <rect x="69" y="21" width="82" height="57" rx="7" fill="#FFFFFF" stroke="#CBE6DD"/>
                <rect x="76" y="28" width="68" height="22" rx="4" fill="#7CBFAF"/>
                <path d="M77 48 113 29h28L104 49Z" fill="#A8D6C8"/>
                <circle cx="118" cy="37" r="4" fill="#60AB98" stroke="#FFFFFF" stroke-width="1.5"/>
                <circle cx="83" cy="63" r="5" fill="#6C8FE5"/>
                <circle cx="97" cy="63" r="5" fill="#6DBDA8"/>
                <circle cx="111" cy="63" r="5" fill="#EAAD7E"/>
                <circle cx="125" cy="63" r="5" fill="#DC92A3"/>
                <circle cx="139" cy="63" r="5" fill="#A690D8"/>
                """,
            "switch" => """
                <rect x="50" y="36" width="53" height="28" rx="14" fill="#8CD0BE"/>
                <circle cx="89" cy="50" r="10" fill="#FFFFFF"/>
                <rect x="117" y="36" width="53" height="28" rx="14" fill="#DBEAE6"/>
                <circle cx="131" cy="50" r="10" fill="#FFFFFF"/>
                """,
            "input" => """
                <rect x="49" y="30" width="122" height="34" rx="7" fill="#DAF0E9"/>
                <rect x="53" y="34" width="114" height="26" rx="5" fill="#FFFFFF" stroke="#6FB9A7"/>
                <path d="M65 47h43m7-6v12" fill="none" stroke="#5EA997" stroke-width="2" stroke-linecap="round"/>
                <circle cx="153" cy="47" r="4" fill="#B5D9D0"/>
                """,
            "autocomplete" => """
                <rect x="60" y="16" width="100" height="22" rx="5" fill="#FFFFFF" stroke="#8CC8B7"/>
                <path d="M71 27h26m5-5v10" fill="none" stroke="#65AF9B" stroke-width="1.8" stroke-linecap="round"/>
                <rect x="60" y="42" width="100" height="40" rx="5" fill="#FFFFFF" stroke="#CDE7DE"/>
                <rect x="65" y="47" width="90" height="10" rx="3" fill="#DFF2EC"/>
                <path d="M72 52h25m-25 11h52m-52 11h59" fill="none" stroke="#71B7A4" stroke-width="2" stroke-linecap="round"/>
                <path d="M100 52h30" fill="none" stroke="#A9D3C8" stroke-width="2" stroke-linecap="round"/>
                """,
            "binding" => """
                <rect x="45" y="34" width="43" height="32" rx="6" fill="#FFFFFF" stroke="#AED7CB"/>
                <rect x="132" y="34" width="43" height="32" rx="6" fill="#DDF2EC" stroke="#AED7CB"/>
                <path d="M54 45h24m-24 9h16m71-9h24m-24 9h16m-75-8h23m-5-4 5 4-5 4m-17 6h-23m5-4-5 4 5 4" fill="none" stroke="#65B09D" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round"/>
                """,
            "codeEditor" => """
                <rect x="48" y="21" width="124" height="58" rx="8" fill="#F5FBF9" stroke="#BADFD4"/>
                <path d="M48 34h124m-101 0v45" fill="none" stroke="#D4EAE3"/>
                <circle cx="58" cy="27.5" r="2" fill="#64AD9B"/>
                <circle cx="64" cy="27.5" r="2" fill="#A9D4C8"/>
                <path d="M58 43h5m-5 9h5m-5 9h5m-5 9h5m24-27h28m-19 9h21m-21 9h38m-47 9h18" fill="none" stroke="#76B8A9" stroke-width="2.3" stroke-linecap="round"/>
                <path d="M122 43h19m-20 9h30m-13 9h10" fill="none" stroke="#A9B4E8" stroke-width="2.3" stroke-linecap="round"/>
                """,
            "collapse" => """
                <rect x="54" y="21" width="112" height="58" rx="7" fill="#FFFFFF" stroke="#CBDFF0"/>
                <rect x="55" y="22" width="110" height="16" rx="5" fill="#E8F2FB"/>
                <rect x="55" y="63" width="110" height="15" rx="5" fill="#F0F6FC"/>
                <path d="m64 29 4 3 4-3m-6 38 3 3-3 3m14-43h37m-37 40h31m-16-23h45m-45 8h35" fill="none" stroke="#78A9CE" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                """,
            "badge" => """
                <rect x="63" y="34" width="40" height="36" rx="8" fill="#E5F0FA"/>
                <rect x="120" y="34" width="40" height="36" rx="8" fill="#E5F0FA"/>
                <path d="M74 46h17v12H74zM74 46l8.5 7.5L91 46m42 13h14m-12-3v-5a5 5 0 0 1 10 0v5" fill="none" stroke="#70A2CB" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round"/>
                <circle cx="100" cy="35" r="8" fill="#E1808F" stroke="#FFFFFF" stroke-width="1.5"/>
                <circle cx="157" cy="35" r="5" fill="#E1808F" stroke="#FFFFFF" stroke-width="1.5"/>
                <path d="M98 33h3l-2 2q4 2-1 3" fill="none" stroke="#FFFFFF" stroke-width="1.1" stroke-linecap="round" stroke-linejoin="round"/>
                """,
            "image" => """
                <rect x="62" y="19" width="96" height="62" rx="8" fill="#FFFFFF" stroke="#BAD6EA"/>
                <rect x="69" y="26" width="82" height="48" rx="5" fill="#E9F3FC"/>
                <circle cx="131" cy="40" r="6" fill="#F0C48C"/>
                <path d="m74 67 22-23 21 23z" fill="#92BEE2"/>
                <path d="m102 67 19-16 24 16z" fill="#6D9CC5"/>
                """,
            "virtualScrollView" => """
                <rect x="59" y="17" width="102" height="65" rx="8" fill="#FFFFFF" stroke="#CFE2F2"/>
                <rect x="66" y="22" width="77" height="9" rx="3" fill="#EDF4FB"/>
                <rect x="66" y="34" width="77" height="9" rx="3" fill="#D8EAF8"/>
                <rect x="66" y="46" width="77" height="9" rx="3" fill="#E8F2FA"/>
                <rect x="66" y="58" width="77" height="9" rx="3" fill="#D8EAF8"/>
                <rect x="66" y="70" width="77" height="7" rx="3" fill="#EDF4FB"/>
                <rect x="150" y="23" width="4" height="53" rx="2" fill="#E2EDF8"/>
                <rect x="150" y="35" width="4" height="21" rx="2" fill="#83ACD0"/>
                """,
            "tooltip" => """
                <rect x="81" y="56" width="58" height="17" rx="5" fill="#FFFFFF" stroke="#A5C7E4"/>
                <path d="M93 64.5h34" fill="none" stroke="#8CB2D4" stroke-width="2" stroke-linecap="round"/>
                <path d="M74 27q0-6 6-6h60q6 0 6 6v15q0 6-6 6h-23l-7 6-7-6H80q-6 0-6-6z" fill="#4E78A2"/>
                <path d="M86 34h48" fill="none" stroke="#F3F8FF" stroke-width="2" stroke-linecap="round"/>
                """,
            "tag" => """
                <rect x="39" y="38" width="42" height="22" rx="5" fill="#DFEEFA"/>
                <rect x="89" y="38" width="42" height="22" rx="5" fill="#E3F4EA"/>
                <rect x="139" y="38" width="42" height="22" rx="5" fill="#FAECDB"/>
                <path d="M49 49h12m6-3 6 6m0-6-6 6" fill="none" stroke="#6294C1" stroke-width="1.6" stroke-linecap="round"/>
                <path d="M99 49h22" fill="none" stroke="#6AAB8E" stroke-width="2" stroke-linecap="round"/>
                <path d="M149 49h22" fill="none" stroke="#C99558" stroke-width="2" stroke-linecap="round"/>
                """,
            "table" => """
                <rect x="46" y="19" width="128" height="62" rx="7" fill="#FFFFFF" stroke="#BDD7EC"/>
                <rect x="47" y="20" width="126" height="15" rx="5" fill="#D8EAF9"/>
                <rect x="47" y="50" width="126" height="15" fill="#EFF6FC"/>
                <path d="M47 35h126M47 50h126M47 65h126M89 19v62m41-62v62" fill="none" stroke="#DBEAF7"/>
                <path d="M56 28h22m20 0h20m21 0h25M56 42h21m21 0h15m26 0h19M56 58h16m26 0h19m22 0h14M56 73h23m19 0h14m27 0h23" fill="none" stroke="#8FB5D7" stroke-width="2" stroke-linecap="round"/>
                """,
            "timeline" => """
                <path d="M71 21v57" fill="none" stroke="#C1DCEF" stroke-width="2" stroke-linecap="round"/>
                <circle cx="71" cy="25" r="5" fill="#6FA6D2" stroke="#EEF6FC"/>
                <circle cx="71" cy="49" r="5" fill="#8BB9DF" stroke="#EEF6FC"/>
                <circle cx="71" cy="73" r="5" fill="#C0DCEF" stroke="#EEF6FC"/>
                <path d="M85 23h55m-55 24h68m-68 24h47" fill="none" stroke="#76A7D1" stroke-width="2.6" stroke-linecap="round"/>
                <path d="M85 30h43m-43 24h49m-49 24h33" fill="none" stroke="#BED7ED" stroke-width="2" stroke-linecap="round"/>
                """,
            "tree" => """
                <path d="M61 26v45h29m-29-24h20m10 0v12h13" fill="none" stroke="#99C1E0" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round"/>
                <rect x="65" y="21" width="15" height="10" rx="3" fill="#7FAED6"/>
                <rect x="81" y="42" width="15" height="10" rx="3" fill="#A6CAE5"/>
                <rect x="104" y="55" width="12" height="9" rx="2" fill="#D3E6F6"/>
                <rect x="90" y="66" width="15" height="10" rx="3" fill="#A6CAE5"/>
                <path d="M85 26h43m-26 21h46m-26 13h40m-52 11h38" fill="none" stroke="#87AFD0" stroke-width="2.3" stroke-linecap="round"/>
                """,
            "chart" => """
                <rect x="49" y="18" width="122" height="64" rx="8" fill="#FFFFFF" stroke="#C9DFEF"/>
                <path d="M62 68h95m-95-13h95m-95-13h95m-95-13h95" fill="none" stroke="#E0EDF8"/>
                <path d="M71 68V53h13v15m8 0V45h13v23m8 0V52h13v16m8 0V34h13v34" fill="#BBDDFA"/>
                <path d="m70 52 26-12 23 5 27-17" fill="none" stroke="#568AB9" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                <circle cx="146" cy="28" r="3" fill="#568AB9"/>
                """,
            "carousel" => """
                <rect x="39" y="33" width="34" height="33" rx="6" fill="#E3EFF9"/>
                <rect x="147" y="33" width="34" height="33" rx="6" fill="#E3EFF9"/>
                <rect x="70" y="24" width="80" height="51" rx="7" fill="#CFDEF7"/>
                <circle cx="128" cy="38" r="5" fill="#F4CD8F"/>
                <path d="m77 66 21-22 21 22z" fill="#83AFD4"/>
                <path d="m103 66 20-16 21 16z" fill="#99C6E3"/>
                <circle cx="102" cy="82" r="2" fill="#A9C8E1"/>
                <circle cx="110" cy="82" r="2.5" fill="#6C9CC7"/>
                <circle cx="118" cy="82" r="2" fill="#A9C8E1"/>
                """,
            "segmented" => """
                <rect x="43" y="35" width="134" height="29" rx="8" fill="#DFEDF8"/>
                <rect x="88" y="38" width="44" height="23" rx="6" fill="#FFFFFF" stroke="#BACFE4"/>
                <path d="M54 49.5h23m23 0h20m23 0h22" fill="none" stroke="#7EA9CF" stroke-width="2.2" stroke-linecap="round"/>
                """,
            "svg" => """
                <path d="M67 68C84 66 82 34 109 33s31 35 45 31" fill="none" stroke="#679DCF" stroke-width="2.2"/>
                <path d="M81 66h-28m38-33h36m9 31h34" fill="none" stroke="#A7C9E7" stroke-width="1.1"/>
                <rect x="64" y="65" width="6" height="6" rx="1" fill="#FFFFFF" stroke="#6C9CCB"/>
                <rect x="106" y="30" width="6" height="6" rx="1" fill="#FFFFFF" stroke="#6C9CCB"/>
                <rect x="151" y="61" width="6" height="6" rx="1" fill="#FFFFFF" stroke="#6C9CCB"/>
                <path d="M83 66v0m-31 0v0m39-33v0m37 0v0m8 31v0m35 0v0" fill="none" stroke="#89B6DC" stroke-width="4" stroke-linecap="round"/>
                """,
            "message" => """
                <rect x="52" y="42" width="116" height="27" rx="7" fill="#F4DEDC"/>
                <rect x="52" y="38" width="116" height="27" rx="7" fill="#FFFFFF" stroke="#EACDCD"/>
                <circle cx="67" cy="51.5" r="6" fill="#78B6A0"/>
                <path d="m64 51 2 2 4-4" fill="none" stroke="#FFFFFF" stroke-width="1.4" stroke-linecap="round" stroke-linejoin="round"/>
                <path d="M80 51.5h62m11-2 4 4m0-4-4 4" fill="none" stroke="#C68189" stroke-width="1.8" stroke-linecap="round"/>
                """,
            "loading" => """
                <circle cx="110" cy="50" r="18" fill="none" stroke="#F2DEE0" stroke-width="6"/>
                <path d="M110 32a18 18 0 0 1 18 18" fill="none" stroke="#C47781" stroke-width="6" stroke-linecap="round"/>
                <circle cx="79" cy="50" r="2.5" fill="#EABCC0"/>
                <circle cx="141" cy="50" r="2.5" fill="#EABCC0"/>
                """,
            "notification" => """
                <rect x="50" y="26" width="120" height="50" rx="8" fill="#F4DEDF"/>
                <rect x="48" y="23" width="120" height="50" rx="8" fill="#FFFFFF" stroke="#EDCED0"/>
                <circle cx="65" cy="41" r="7" fill="#E5A2A8"/>
                <path d="M65 38v3m0 3v0" fill="none" stroke="#FFFFFF" stroke-width="1.4" stroke-linecap="round"/>
                <path d="M79 37h59m-59 10h64m-64 9h46m26-22 6 6m0-6-6 6" fill="none" stroke="#C98C93" stroke-width="2" stroke-linecap="round"/>
                """,
            "popconfirm" => """
                <path d="M60 23q0-5 5-5h90q5 0 5 5v36q0 5-5 5h-38l-7 7-7-7H65q-5 0-5-5z" fill="#FFFFFF" stroke="#EBCED0"/>
                <circle cx="73" cy="34" r="5" fill="#EFBB83"/>
                <path d="M84 34h62" fill="none" stroke="#CA8D94" stroke-width="2.1" stroke-linecap="round"/>
                <rect x="105" y="46" width="19" height="10" rx="3" fill="#F4E2E3"/>
                <rect x="128" y="46" width="21" height="10" rx="3" fill="#CD838C"/>
                <rect x="83" y="75" width="54" height="12" rx="4" fill="#F0DEE0"/>
                """,
            "modal" => """
                <rect x="43" y="18" width="134" height="64" rx="8" fill="#E7D9E5"/>
                <path d="M53 30h26m-26 8h23m64 27h26m-26 7h15" fill="none" stroke="#D7BECB" stroke-width="2" stroke-linecap="round"/>
                <rect x="68" y="27" width="84" height="47" rx="6" fill="#FFFFFF" stroke="#E4BAC2"/>
                <path d="M77 37h40m-40 11h59m-59 8h35m25-20 5 5m0-5-5 5" fill="none" stroke="#C78A95" stroke-width="1.8" stroke-linecap="round"/>
                <rect x="124" y="61" width="19" height="7" rx="2" fill="#CE8B97"/>
                """,
            "progress" => """
                <rect x="50" y="32" width="120" height="9" rx="4.5" fill="#F2DEE1"/>
                <rect x="50" y="32" width="88" height="9" rx="4.5" fill="#CF8791"/>
                <rect x="50" y="57" width="120" height="9" rx="4.5" fill="#F2DEE1"/>
                <rect x="50" y="57" width="52" height="9" rx="4.5" fill="#E2A7AE"/>
                """,
            "watermark" => """
                <rect x="48" y="21" width="124" height="58" rx="8" fill="#FFFFFF" stroke="#ECCFD4"/>
                <path d="m59 38 14-7m15 7 14-7m15 7 14-7m15 7 14-7m-101 24 14-7m15 7 14-7m15 7 14-7m15 7 14-7m-101 24 14-7m15 7 14-7m15 7 14-7m15 7 14-7" fill="none" stroke="#DBA2AF" stroke-width="2.2" stroke-linecap="round"/>
                """,
            "sdl3" => """
                <rect x="50" y="25" width="120" height="50" rx="8" fill="#FFF8EF" stroke="#EACDAB"/>
                <path d="M50 38h120" fill="none" stroke="#ECD4B7"/>
                <circle cx="60" cy="31" r="2" fill="#D5A16A"/>
                <circle cx="66" cy="31" r="2" fill="#E4B783"/>
                <circle cx="72" cy="31" r="2" fill="#EBD0AD"/>
                <path d="M61 58h16l8-11 8 17 9-10h15l6-7 8 14 9-8h18" fill="none" stroke="#BE8855" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                """,
            "webView" => """
                <rect x="47" y="22" width="126" height="56" rx="8" fill="#FFFFFF" stroke="#E9CFB1"/>
                <path d="M47 37h126" fill="none" stroke="#ECD5BA"/>
                <circle cx="57" cy="30" r="2" fill="#D69760"/>
                <circle cx="63" cy="30" r="2" fill="#E1AF80"/>
                <rect x="75" y="27" width="77" height="6" rx="3" fill="#F5E6D4"/>
                <rect x="55" y="44" width="42" height="27" rx="4" fill="#F2DABD"/>
                <path d="M106 47h57m-57 9h52m-52 9h36" fill="none" stroke="#DAB68D" stroke-width="2.5" stroke-linecap="round"/>
                """,
            "gamepad" => """
                <path d="M79 38q8-9 18-7h27q11-2 19 7l9 19q5 11-1 13-5 3-12-5l-7-9H88l-7 9q-7 8-12 5-6-2-1-13z" fill="#FAE9D6" stroke="#D7AF81" stroke-width="1.5" stroke-linejoin="round"/>
                <path d="M81 48h12m-6-6v12m17-6h10" fill="none" stroke="#BF8B55" stroke-width="2.5" stroke-linecap="round"/>
                <circle cx="135" cy="43" r="2.5" fill="#D39D64"/>
                <circle cx="140" cy="48" r="2.5" fill="#C28E59"/>
                <circle cx="130" cy="48" r="2.5" fill="#E0B58B"/>
                <circle cx="135" cy="53" r="2.5" fill="#D39D64"/>
                """,
            "filePicker" => """
                <path d="M66 33q0-6 6-6h26l8 8h42q6 0 6 6v29q0 5-5 5H71q-5 0-5-5z" fill="#EAC8A0" stroke="#D6AD7F"/>
                <path d="M72 44h75v27H72z" fill="#FEF9F2"/>
                <path d="M64 49h90l-5 22q-1 5-6 5H75q-6 0-7-5z" fill="#F5DFC4" stroke="#D6AD7F" stroke-linejoin="round"/>
                <path d="M94 60h31" fill="none" stroke="#D3AB81" stroke-width="2" stroke-linecap="round"/>
                """,
            "usbCamera" => """
                <rect x="72" y="28" width="76" height="29" rx="13" fill="#F2DBC0" stroke="#D6B189"/>
                <circle cx="110" cy="42.5" r="9" fill="#C99C72"/>
                <circle cx="110" cy="42.5" r="4.5" fill="#FFEFDD"/>
                <circle cx="134" cy="42.5" r="2.2" fill="#7BAB97"/>
                <path d="M110 57v12m-21 4h42" fill="none" stroke="#CCA27F" stroke-width="4" stroke-linecap="round"/>
                """,
            _ => """
                <rect x="76" y="26" width="68" height="48" rx="8" fill="#E1E7FD"/>
                <path d="M89 40h42m-42 10h34m-34 10h39" fill="none" stroke="#8DA0DB" stroke-width="2.4" stroke-linecap="round"/>
                """
        };
    }
}
