using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;

public class LocalisationManager : MonoBehaviour
{
    [SerializeField] public TMP_FontAsset HindiFont;
    [SerializeField] public TMP_FontAsset GujratiFont;
    [SerializeField] public TMP_FontAsset EnglishFont;
    public string ActiveLanguage;

    HashSet<string> uniqueTexts = new HashSet<string>();

    [SerializeField] public GameObject[] languagesImages;
    public Sprite selectedSprite;
    public Sprite deSelectedSprite;

    private class TranslationSet
    {
        public string English { get; set; }
        public string Gujarati { get; set; }
        public string Hindi { get; set; }

        public TranslationSet(string english, string gujarati, string hindi)
        {
            English = english;
            Gujarati = gujarati;
            Hindi = hindi;
        }

        // Check if the set contains the input string in any language
        public bool Contains(string input)
        {
            return English == input || Gujarati == input || Hindi == input;
        }

        // Get the translation for the specified language
        public string GetTranslation(string targetLanguage)
        {
            switch (targetLanguage.ToLower())
            {
                case "english": return English;
                case "gujarati": return Gujarati;
                case "hindi": return Hindi;
                default: return null;
            }
        }
    }

    // List of translation sets
    private List<TranslationSet> translationSets;
    public TMP_Text HeadingLangText;

    public AudioManager audioManager;


    public void ResetLanguageBtnSprite() // Fixed typo in method name
    {
        foreach (var image in languagesImages)
        {
            if (image != null) // Null check for GameObject
            {
                Image imgComponent = image.GetComponent<Image>();
                if (imgComponent != null) // Null check for Image component
                {
                    imgComponent.sprite = deSelectedSprite;
                }
                else
                {
                    Debug.LogError($"No Image component found on GameObject '{image.name}' in languagesImages");
                }
            }
            else
            {
                Debug.LogError("Null GameObject found in languagesImages array");
            }
        }
    }

    public void SelectLanguageSprite(int i) // Fixed typo in method name
    {
        if (i >= 0 && i < languagesImages.Length) // Validate index
        {
            GameObject image = languagesImages[i];
            if (image != null) // Null check for GameObject
            {
                Image imgComponent = image.GetComponent<Image>();
                if (imgComponent != null) // Null check for Image component
                {
                    imgComponent.sprite = selectedSprite;
                }
                else
                {
                    Debug.LogError($"No Image component found on GameObject '{image.name}' at index {i} in languagesImages");
                }
            }
            else
            {
                Debug.LogError($"Null GameObject at index {i} in languagesImages array");
            }
        }
        else
        {
            Debug.LogError($"Invalid index {i} for languagesImages array (length: {languagesImages.Length})");
        }
    }

    public void SetLanguage(int index)
    {
        ResetLanguageBtnSprite();
        SelectLanguageSprite(index);
        if (index == 0)
        {
            ActiveLanguage = "English";
            HeadingLangText.font = EnglishFont;
            HeadingLangText.fontStyle = FontStyles.Normal;
            HeadingLangText.text = "English";
            

        }
        else if (index == 1)
        {
            ActiveLanguage = "Gujarati";
            HeadingLangText.font = GujratiFont;
            HeadingLangText.fontStyle = FontStyles.Bold;
            HeadingLangText.text = "U]HZFTL";
        }
        else if (index == 2)
        {
            ActiveLanguage = "Hindi";
            HeadingLangText.font = HindiFont;
            HeadingLangText.text = "Hindi";
        }
        audioManager.SetLanguage(ActiveLanguage);
    }
    void Start()
    {
        // Initialize the translation sets
        translationSets = new List<TranslationSet>
{
    new TranslationSet("Insectivorous Plant", "SL8FCFZL JG:5lT", "कीटभक्षी पौधा"),
    new TranslationSet("Autotrophic Plant", ":JI\\5MQFL JG:5lT", "स्वपोषी पौधा"),
    new TranslationSet("Parasitic Plant", "5ZM5“JL JG:5lT", "परजीवी पौधा"),
    new TranslationSet("Pea Plant", "J8F6FGL JG:5lT", "मटर का पौधा"),
    new TranslationSet("Symbiotic plant", ";C“JL JG:5lT", "मृतजीवी"),
    new TranslationSet("Saprophytic plant", "D'TM5“JL JG:5lT", "मृतजीवी"),
    new TranslationSet("Introduction", "5lZRI", "परिचय"),
    new TranslationSet("<b>Introduction</b>", "<b>5lZRI</b>", "ifjp;"),
     new TranslationSet("<b>Question</b>", "<b>›xG</b>", "ç'u"),
    new TranslationSet("Labels", ",[A<;", "लेबल"),
    new TranslationSet("Activity", "›J'lø", "गतिविधि"),
    new TranslationSet("Quiz", "›xGMøZL", "क्विज़"),
    new TranslationSet("<b>Modes of Nutrition in Plants<b>", "<b>JG:5lTDF\\ 5MQF6GL 5\u00a3lTVM</b>", "पौधों में पोषण के तरीके"),
    new TranslationSet(
        "● <indent=2em><b>Nutrition</b> is the process of getting food.</indent><br>● <indent=2em>Plants get their food mainly through two modes of nutrition: <b>autotrophic</b> and <b>heterotrophic nutrition</b>.</indent><br><br>● <indent=2em><b>Autotrophic Nutrition:</b></indent><br><indent=2em>This type of nutrition is found in most green plants, including green algae. In this mode, plants make their food through a process called <b>photosynthesis</b>. During photosynthesis, plants use carbon dioxide, water, sunlight, and chlorophyll to prepare food and release oxygen. Plants that can do this are called <b>autotrophic plants</b>.</indent><br><br>● <indent=2em><b>Heterotrophic Nutrition:</b></indent><br><indent=2em>In this mode, plants cannot make their own food because they do not have chlorophyll, so they can’t perform photosynthesis. These plants depend on other plants to get their food. Plants that rely on others for food are known as <b>heterotrophic plants</b>.</indent><br><br>● <indent=2em>Some plants can make their own food through photosynthesis, but they also eat insects to get the nitrogen they need. These plants are called <b>insectivorous plants</b>.</indent>",
         "● <indent=2em><b>5MQF6</b> V[ BMZFS D[/JJFGL ›lS|IF K[P</indent><br>● <indent=2em>JG:5lT D]bItJ[ 5MQF6GL A[ 5£lTVM £FZF 5MTFGM BMZFS D[/J[ K[o :JI\\5MQFL VG[ 5ZFJ,\\AL 5MQF6P</indent><br><br>● <indent=2em><b>:JI\\5MQFL 5MQF6o</b></indent><br><indent=2em>VF ›SFX;\\`,[QF6 ,L, ;lCTGL DM8FEFUGL ,L,L JG:5lTDF\\ HMJF D/[ K[P</indent><br><indent=2em>VF 5MQF6DF\\ JG:5lT ›SFX;\\`,[QF6 GFDGL ›lS|IF £FZF 5MTFGM BMZFS HFT[ AGFJ[ K[P</indent><br><indent=2em>›SFX;\\`,[QF6 NZlDIFG JG:5lT BMZFS AGFJJF VG[ VM¬S;HG D]ST SZJF DF8[ SFA\"G 0FIMS;F>0 5F6L4 ;}I\"›SFX VG[ ClZTßjIGM p5IMU SZ[ K[P</indent><br><indent=2em>H[ JG:5lT VF SZL XS[ K[ T[G[ :JI\\5MQFL JG:5lT SC[JFDF\\ VFJ[ K[P</indent><br><br>● <indent=2em><b>5ZFJ,\\AL 5MQF6o</b></indent><br><indent=2em>VF 5MQF6DF\\ JG:5lT 5MTFGM BMZFS AGFJL XSTL GYL SFZ6 S[ T[DF\\ ClZTßjI GYL4</indent><br><indent=2em>T[YL T[VM ›SFX;\\`,[QF6 SZL XSTL GYLP</indent><br><indent=2em>VF JG:5lT 5MTFGM BMZFS D[/JJF DF8[ VgI JG:5lT 5Z VFWFZ ZFB[ K[P</indent><br><indent=2em>H[ JG:5lT BMZFS DF8[ ALHF 5Z VFWFZ ZFB[ K[ T[G[ 5ZFJ,\\AL JG:5lT SC[JFDF\\ VFJ[ K[P</indent><br><br>● <indent=2em>S[8,LS JG:5lT ›SFX;\\`,[QF6 £FZF 5MTFGM BMZFS HFT[ AGFJL XS[ K[</indent><br><indent=2em>5Z\\T] T[VM H~ZL GF>8=MHG D[/JJF DF8[ SL8SM 56 BFI K[P</indent><br><indent=2em>VF JG:5lTG[ SL8FCFZL JG:5lT SC[JFDF\\ VFJ[ K[P</indent><br>",
        "पोषण भोजन प्राप्त करने की प्रक्रिया है। पौधे मुख्य रूप से दो पोषण विधियों के माध्यम से अपना भोजन प्राप्त करते हैं: स्वपोषी और परपोषी पोषण। स्वपोषी पोषण: इस प्रकार का पोषण अधिकांश हरे पौधों में पाया जाता है, जिसमें हरी शैवाल शामिल हैं। इस विधि में, पौधे प्रकाश संश्लेषण नामक प्रक्रिया के माध्यम से अपना भोजन बनाते हैं। प्रकाश संश्लेषण के दौरान, पौधे कार्बन डाइऑक्साइड, पानी, सूर्यप्रकाश और क्लोरोफिल का उपयोग करके भोजन तैयार करते हैं और ऑक्सीजन छोड़ते हैं। जो पौधे ऐसा कर सकते हैं, उन्हें स्वपोषी पौधे कहा जाता है। परपोषी पोषण: इस विधि में, पौधे अपना भोजन नहीं बना सकते क्योंकि उनके पास क्लोरोफिल नहीं होता, इसलिए वे प्रकाश संश्लेषण नहीं कर सकते। ये पौधे भोजन प्राप्त करने के लिए अन्य पौधों पर निर्भर करते हैं। जो पौधे भोजन के लिए दूसरों पर निर्भर करते हैं, उन्हें परपोषी पौधे कहा जाता है। कुछ पौधे प्रकाश संश्लेषण के माध्यम से अपना भोजन बना सकते हैं, लेकिन वे जरूरी नाइट्रोजन प्राप्त करने के लिए कीड़े खाते हैं। इन पौधों को कीटभक्षी पौधे कहा जाता है।"
    ),
    new TranslationSet("Continue", "RF,] ZFBM", "जारी रखें"),
    new TranslationSet("<b>Replenishment of Nutrients in Soil</b>", "<b>HDLGDF\\ 5MQFSTtJMGM ;\\RI</b>", "मिट्टी में पोषक तत्वों की पुनःपूर्ति"),
    new TranslationSet(
        "● <indent=2em>Plants absorb minerals and nutrients from the soil for their growth and development.</indent><br>● <indent=2em>Over time, the soil loses nutrients, which need to be replaced.</indent><br>● <indent=2em>Nitrogen is an important nutrient because it helps make proteins and genetic material in plants.</indent><br>● <indent=2em>Nutrients like nitrogen can be replenished using fertilisers (chemicals added to the soil).</indent><br>● <indent=2em>Nitrogen can also be replenished naturally through a process called biological nitrogen fixation.</indent><br>● <indent=2em>Rhizobium bacteria in the root nodules of leguminous plants help with nitrogen fixation.</indent><br>● <indent=2em>These bacteria convert nitrogen from the air into forms that plants can easily use.</indent><br>● <indent=2em>The relationship between Rhizobium bacteria and leguminous plants is called symbiosis.</indent><br>",
        "● <indent=2em>JG:5lT T[DGF J'l£ VG[ lJSF; DF8[ HDLGDF\\YL BGLH1FFZM VG[ 5MQFSTtJMG]\\ XMQF6 SZ[ K[P</indent><br>● <indent=2em>;DI HTF\\4 HDLG 5MQFSTtJM U]DFJ[ K[4 H[G[ OZL pD[ZJFGL H~Z 50[ K[P</indent><br>● <indent=2em>GF>8=MHG V[S DCtJ5}6\" 5MQFSTtJ K[ SFZ6 S[ T[ JG:5lTDF\\ ›M8LG VG[ VFG]J\\lXS 5NFY\" AGFJJFDF\\ DNN SZ[ K[P</indent><br>● <indent=2em>ZF;FIl6S BFTZ sHDLGDF\\ pD[ZFTF ZF;FIl6S 5NFYM\"fGM p5IMU SZLG[ GF>8=MHG H[JF 5MQFSTtJM 5}ZF 5F0L XSFI K[P </indent><br>● <indent=2em> H{lJS GF>8=MHG :YF5G GFDGL ›lÃIF £FZF 56\" GF>8=MHG S]NZTL ZLT[ 5}Z]\\ 5F0L XSFI K[P </indent><br>● <indent=2em>S9M/ JU\"GL JG:5lTGF D}/DF\\ ZC[,F ZF.hMlAID A[S8[lZIF GF.8=MHG :YF5GDF\\ DNN SZ[ K[P</indent><br>● <indent=2em>VF A[S8[lZIF CJFDF\\YL GF>8=MHGG[ V[JF :J~5MDF\\ ~5F\\TlZT SZ[ K[ H[GM p5IMU JG:5lT ;Z/TFYL SZL XS[ K[P</indent><br>● <indent=2em>ZF.hMlAID A[S8[lZIF VG[ S9M/ JU\"GL JG:5lT JrR[GF ;\\A\\WG[ ;C“JG SC[JFDF\\ VFJ[ K[P </indent> ",
        "पौधे अपने विकास और वृद्धि के लिए मिट्टी से खनिज और पोषक तत्वों को अवशोषित करते हैं। समय के साथ, मिट्टी पोषक तत्वों को खो देती है, जिन्हें फिर से भरने की जरूरत होती है। नाइट्रोजन एक महत्वपूर्ण पोषक तत्व है क्योंकि यह पौधों में प्रोटीन और आनुवंशिक सामग्री बनाने में मदद करता है। नाइट्रोजन जैसे पोषक तत्वों को उर्वरकों (मिट्टी में डाले गए रसायनों) का उपयोग करके फिर से भरा जा सकता है। नाइट्रोजन को प्राकृतिक रूप से जैविक नाइट्रोजन स्थिरीकरण नामक प्रक्रिया के माध्यम से भी फिर से भरा जा सकता है। फलीदार पौधों की जड़ों की गाँठों में मौजूद राइज़ोबियम बैक्टीरिया नाइट्रोजन स्थिरीकरण में मदद करते हैं। ये बैक्टीरिया हवा से नाइट्रोजन को ऐसे रूप में बदलते हैं जिसे पौधे आसानी से उपयोग कर सकते हैं। राइज़ोबियम बैक्टीरिया और फलीदार पौधों के बीच का संबंध सहजीवन कहलाता है।"
    ),
    new TranslationSet(
        "Parasitic plants do not have chlorophyll and rely on host plants to get their food. Cuscuta, also known as Amarbel, is a type of parasitic plant that wraps around the stem and leaves of a host plant to take nutrients from it.",
        "5ZM5“JL JG:5lTDF\\ ClZTßjI CMT]\\ GYL VG[ T[VM T[DGF BMZFS DF8[ IHDFG JG:5lT 5Z VFWFZ ZFB[ K[P\nS]:S]8F4 H[G[ VDZJ[, TZLS[ 56 VM/BJFDF\\ VFJ[ K[4 T[ V[S ›SFZGL 5ZM5“JL JG:5lT K[ H[ 5MQFSTtJMG[ XMQFJF DF8[ IHDFG JG:5lTGF ›SF\\0 VG[ 5F\\N0FVMGL VF;5F; ,5[8FI K[P",
        "परजीवी पौधों में क्लोरोफिल नहीं होता और वे अपना भोजन प्राप्त करने के लिए मेजबान पौधों पर निर्भर करते हैं। कस्कूटा, जिसे अमरबेल के नाम से भी जाना जाता है, एक प्रकार का परजीवी पौधा है जो मेजबान पौधे के तने और पत्तियों के चारों ओर लपेटकर उससे पोषक तत्व लेता है।"
    ),
    new TranslationSet(
        "Plants like the pitcher plant can make their own food through photosynthesis, but they also eat insects to get the nitrogen they need.\n",
        "S/X56\" H[JL JG:5lT ›SFX;\\`,[QF6 \u00a3FZF 5MTFGM BMZFS AGFJL XS[ K[4 5Z\\T] T[VM H~ZL GF>8=MHG D[/JJF DF8[ SL8SMGM 56 VFCFZ TZLS[ p5IMU SZ[ K[P",
        "घट पौधे जैसे पौधे प्रकाश संश्लेषण के माध्यम से अपना भोजन बना सकते हैं, लेकिन वे जरूरी नाइट्रोजन प्राप्त करने के लिए कीड़े भी खाते हैं।"
    ),
    new TranslationSet(
        "Green algae are autotrophic plants because they have chlorophyll, which helps them make their own food through photosynthesis.",
        ",L, V[ :JI\\5MQFL JG:5lT K[ SFZ6 S[ T[DF\\ ClZTßjI CMI K[4 H[ T[G[ ›SFX;\\`,[QF6 \u00a3FZF 5MTFGM BMZFS AGFJJFDF\\ DNN SZ[ K[P",
        "हरी शैवाल स्वपोषी पौधे हैं क्योंकि उनके पास क्लोरोफिल होता है, जो उन्हें प्रकाश संश्लेषण के माध्यम से अपना भोजन बनाने में मदद करता है।"
    ),
    new TranslationSet("Leaf", "56\"", "पत्ता"),
    new TranslationSet("Root Nodule", "D}/U\\l0SF", "जड़ की गाँठ"),
    new TranslationSet("Root", "D}/", "जड़"),
    new TranslationSet("Rhizobium Bacteria", "ZF.hMlAID A[S8[lZIF", "राइज़ोबियम बैक्टीरिया"),
    new TranslationSet(
        "Organisms that live together and share both shelter and nutrients show symbiotic mode of nutrition. A pea plant is a type of legume that has long green pods filled with edible green seeds.",
        "H[ ;“JM ;FY[ ZC[ K[ VG[ VFzI VG[ 5MQFSTtJM A\\G[ JC[\\R[ K[ T[VM 5MQF6GL ;C“JG 5\u00a3lT NXF\"J[ K[P J8F6FGM KM0 V[S ›SFZG]\\ S9M/ K[ H[DF\\ BFn ,L,F ALHYL EZ[,L ,F\\AL ,L,L XƒUM CMI K[P",
        "मटर का पौधा एक प्रकार का फलीदार पौधा है जिसमें लंबी हरी फलियाँ होती हैं जो खाने योग्य हरे बीजों से भरी होती हैं।"
    ),
    new TranslationSet(
        "A root nodule is a small, round swelling found on the roots of leguminous plants like the pea plant. It contains Rhizobium bacteria that help in fixing nitrogen from the air.",
        "D}/U\\l0SFV[ V[S GFGL4 UM/FSFZ ZRGF K[ H[ J8F6F H[JF S9M/ JU\"GL JG:5lTGF D}/ 5Z HMJF D/[ K[P  T[DF\\  ZF.hMlAID A[S8[lZIF CMI K[ H[ JFTFJZ6DF\\GM GF>8=MHG ,> XS[ K[P",
        "जड़ की गाँठ फलीदार पौधों जैसे मटर के पौधे की जड़ों पर पाई जाने वाली एक छोटी, गोल सूजन होती है। इसमें राइज़ोबियम बैक्टीरिया होते हैं जो हवा से नाइट्रोजन स्थिरीकरण में मदद करते हैं।"
    ),
    new TranslationSet(
        "The root is the part of a plant that grows downward. It holds the plant firmly in place, absorbs water and minerals from the soil, and stores food.",
        "D}/ V[ JG:5lTGM T[ EFU K[ H[  \nGLR[ TZO pU[ K[P T[ JG:5lTG[ DHA}TLYL HS0L ZFB[ K[4  \nHDLGDF\\YL 5F6L VG[ BGLH1FFZM XMQFL ,[ K[  \nVG[ BMZFSGM ;\\uZC SZ[ K[P",
        "जड़ पौधे का वह हिस्सा है जो नीचे की ओर बढ़ता है। यह पौधे को मजबूती से स्थिर रखता है, मिट्टी से पानी और खनिजों को अवशोषित करता है, और भोजन का भंडारण करता है।"
    ),
    new TranslationSet(
        "A leaf is an important part of the plant, usually green in colour, and helps make food through photosynthesis.",
        "5\"6 V[ JG:5lTG]\\ V[S DCtJ5}\"6 V\\U K[4 \nH[ ;FDFgI ZLT[ ,L,F Z\\UG]\\ CMI K[4 VG[ ›SFX;\\`,[QF6 \u00a3FZF  \nBMZFS AGFJJFDF\\ DNN SZ[ K[P",
        "पत्ता पौधे का एक महत्वपूर्ण हिस्सा है, आमतौर पर हरे रंग का होता है, और प्रकाश संश्लेषण के माध्यम से भोजन बनाने में मदद करता है।"
    ),
    new TranslationSet(
        "Rhizobium bacteria live in the root nodules of leguminous plants. They help convert nitrogen from the air into a form that plants can use to grow.",
        "ZF.hMlAID A[S8[lZIF S9M/ JU\"GL JG:5lTGL D}/U\\l0SFDF\\ ZC[ K[P T[VM CJFDF\\YL GF>8=MHGG[ V[JF :J~5DF\\ ~5F\\TlZT SZJFDF\\ DNN SZ[ K[ H[GM p5IMU JG:5lT lJSF; DF8[ SZL XS[P",
        "राइज़ोबियम बैक्टीरिया फलीदार पौधों की जड़ों की गाँठों में रहते हैं। वे हवा से नाइट्रोजन को ऐसे रूप में बदलने में मदद करते हैं जिसे पौधे बढ़ने के लिए उपयोग कर सकते हैं।"
    ),

    new TranslationSet(
        "Saprophytes make their food by breaking down dead and decaying plants and animals. They release special chemicals called enzymes to break the matter into simple substances, which they then absorb as nutrients.Such organisms with saprotrophic modes of nutrition are called saprotrophs.",
        "D'TM5“JL D'T VG[ ;0L UI[,L JG:5lT \nVG[ ›F6LVMGF lJ38GYL 5MTFGM BMZFS AGFJ[ K[P  \nT[VM pt;[RSM GFDGF BF; Z;FI6MGM :+FJ SZ[ K[ H[ ßjIG]\\ ;Z/ 5NFYM\"DF\\ lJ38G SZ[ K[ H[G[ T[VM 5KL 5MQFSTtJM TZLS[ XMQFL ,[ K[PH[ ;“JM D'TM5“JL 5MQF6 5£lT WZFJ[ K[ T[DG[ D'TM5“JL SC[JFDF\\ VFJ[ K[P",
        "राइज़ोबियम बैक्टीरिया फलीदार पौधों की जड़ों की गाँठों में रहते हैं। वे हवा से नाइट्रोजन को ऐसे रूप में बदलने में मदद करते हैं जिसे पौधे बढ़ने के लिए उपयोग कर सकते हैं।"
    ),

    // new TranslationSet("00:00", "00:00", "00:00"), // Kept as is (time format)
    // new TranslationSet("00:04", "00:04", "00:04"), // Kept as is (time format)
    new TranslationSet(
        "Click on the algae to learn how autotrophic plants get their nutrition.",
        ":JI\\5MQFL JG:5lT 5MTFG]\\ 5MQF6 S[JL ZLT[ D[/J[ K[ T[ HF6JF DF8[ ,L, 5Z ¬§S SZMP",
        "स्वपोषी पौधे अपना पोषण कैसे प्राप्त करते हैं, यह जानने के लिए शैवाल पर क्लिक करें।"
    ),
    new TranslationSet("Message", ";\\N[X", "संदेश"),
    new TranslationSet(
        "Green algae are autotrophic plants that make their own food through photosynthesis. They use carbon dioxide, water, sunlight, and chlorophyll to produce food and oxygen. The oxygen released during photosynthesis dissolves in water, providing oxygen for aquatic animals.",
        ",L, :JI\\5MQFL JG:5lT K[ H[ ›SFX;\\`,[QF6 \u00a3FZF 5MTFGM BMZFS AGFJ[ K[P\nT[VM BMZFS VG[ VM¬S;HG pt5gG SZJF DF8[ SFA\"G 0FIMS;F>04 5F6L4 ;}I\"›SFX VG[ ClZTßjIGM p5IMU SZ[ K[P ›SFX;\\`,[QF6 NZlDIFG D]ST YTM VM¬S;HG 5F6LDF\\ VMU/L HFI K[4 H[GFYL H/RZ ›F6LVMG[ VM¬S;HG D/[ K[P\n",
        "हरी शैवाल स्वपोषी पौधे हैं जो प्रकाश संश्लेषण के माध्यम से अपना भोजन बनाते हैं। वे कार्बन डाइऑक्साइड, पानी, सूर्यप्रकाश और क्लोरोफिल का उपयोग करके भोजन और ऑक्सीजन उत्पन्न करते हैं। प्रकाश संश्लेषण के दौरान निकलने वाली ऑक्सीजन पानी में घुल जाती है, जो जलीय जानवरों के लिए ऑक्सीजन प्रदान करती है।"
    ),
    new TranslationSet("Ok", "AZFAZ", "ठीक"),
    new TranslationSet("O2", "VMSl;HG", "ऑक्सीजन"),
    new TranslationSet("CO2", "SF\"AG 0FIMS;F>0", "कार्बन डाइऑक्साइड"),
    new TranslationSet("Question", "›xG", "प्रश्न"),
    new TranslationSet(
        "Algae can produce their own food using sunlight, carbon dioxide, and water. What type of nutrition does this process represent?",
        ",L, ;}I\"›SFX4 SFA\"G 0FIMS;F>0 VG[ 5F6LGM p5IMU SZLG[ 5MTFGM BMZFS AGFJL XS[ K[P VF ›lS|IF SIF ›SFZG]\\ 5MQF6 NXF\"J[ K[m",
        "शैवाल सूर्यप्रकाश, कार्बन डाइऑक्साइड और पानी का उपयोग करके अपना भोजन उत्पन्न कर सकते हैं। यह प्रक्रिया किस प्रकार के पोषण को दर्शाती है?"
    ),
    new TranslationSet("Parasitic nutrition", "5Z5MQFL 5MQF6", "परजीवी पोषण"),
    new TranslationSet("Autotrophic nutrition", ":JI\\5MQFL 5MQF6", "स्वपोषी पोषण"),
    new TranslationSet("Saprotrophic nutrition", "D'TM5“JL 5MQF6", "मृतजीवी पोषण"),
    new TranslationSet("Insectivorous nutrition", "SL8FCFZL 5MQF6", "कीटभक्षी पोषण"),
    new TranslationSet("Submit", ";AlD8", "जमा करें"),
    new TranslationSet(
        "Click on the tree to learn how the parasitic plant gets its nutrition",
        "5ZM5“JL JG:5lTG[ 5MQF6 S[JL ZLT[ D/[ K[ T[ HF6JF DF8[ JG:5lT 5Z ¬§S SZMP",
        "परजीवी पौधा अपना पोषण कैसे प्राप्त करता है, यह जानने के लिए वृक्ष पर क्लिक करें"
    ),
    new TranslationSet(
        "The Cuscuta plant doesn’t have roots, leaves, or chlorophyll. <br>It has a thin, flexible stem that wraps around the stem and leaves of a host plant.<br>Its yellowish stem grows root-like parts that enter the host plant’s tissue to take nutrients.",
        "VDZJ[,GL JG:5lTDF\\ D}/4 56\" S[ ClZTßjI CMT]\\ GYLP\nT[DF\\ V[S 5FT/]\\4 S}D/]\\ ›SF\\0 CMI K[ H[ IHDFG JG:5lTGF ›SF\\0 VG[ 56\"GL VF;5F; JL\\8/FI[,]\\ CMI K[P\nT[GF 5L/F Z\\UGF ›SF\\0DF\\ D}/ H[JF EFUM pU[ K[ H[ 5MQFSTtJM XMQFJF DF8[ IHDFG JG:5lTGL 5[XLVMDF\\ ›J[X SZ[ K[P",
        "कस्कूटा पौधे में जड़ें, पत्तियाँ या क्लोरोफिल नहीं होते। इसका पतला, लचीला तना मेजबान पौधे के तने और पत्तियों के चारों ओर लपेटता है। इसका पीला तना जड़ जैसे हिस्से उगाता है जो मेजबान पौधे के ऊतकों में प्रवेश करके पोषक तत्व लेता है।"
    ),
    new TranslationSet(
        "In a parasitic relationship between two plants, how is the parasite benefitted?",
        "A[ JG:5lT JrR[GF 5ZM5“JL ;\\A\\WDF\\4 5ZM5“JLG[ S[JL ZLT[ OFINM YFI K[m",
        "दो पौधों के बीच परजीवी संबंध में परजीवी को कैसे लाभ होता है?"
    ),
    new TranslationSet("It produces its own food through photosynthesis.", "T[ ›SFX;\\`,[QF6 \u00a3FZF 5MTFGM BMZFS AGFJ[ K[P", "यह प्रकाश संश्लेषण के माध्यम से अपना भोजन उत्पन्न करता है।"),
    new TranslationSet("It receives water and nutrients from the host plant.", "T[ IHDFG JG:5lTDF\\YL 5F6L VG[ 5MQFSTtJM D[/J[ K[P", "यह मेजबान पौधे से पानी और पोषक तत्व प्राप्त करता है।"),
    new TranslationSet("It helps the host plant grow faster.", "T[ IHDFG JG:5lTG[ h05YL JWJFDF\\ DNN SZ[ K[P", "यह मेजबान पौधे को तेजी से बढ़ने में मदद करता है।"),
    new TranslationSet("It provides shelter for other organisms.", "T[ VgI “JM DF8[ J;JF8 5}ZM 5F0[ K[P", "यह अन्य जीवों के लिए आश्रय प्रदान करता है।"),
    new TranslationSet(
        "Click on the insectivorous plant to learn how it gets its nutrition",
        "JG:5lTG[ 5MQF6 S[JL ZLT[ D/[ K[ T[ HF6JF DF8[ T[GF 5Z ¬§S SZMP",
        "कीटभक्षी पौधा अपना पोषण कैसे प्राप्त करता है, यह जानने के लिए उस पर क्लिक करें"
    ),
    new TranslationSet(
        "The pitcher plant grows in soil that lacks nitrogen, so it eats insects to get the nitrogen it needs. Its bright colour attracts insects, which fall into the pitcher when they land on it. The lid shuts, trapping the insect inside. The pitcher contains a liquid with digestive enzymes that break down the insect for nutrients.",
        "S/X56\" JG:5lT V[JL HDLGDF\\ pU[ K[ H[DF\\ GF>8=MHG VMKM CMI K[4 T[YL T[ H~ZL GF>8=MHG D[/JJF DF8[ SL8SMGM VFCFZ TZLS[ p5IMU SZ[ K[P\nT[GM T[H:JL Z\\\\U SL8SMG[ VFSQF\"[ K[4 H[ S/X56\"DF\\ ›J[XTFGL ;FY[ H T[DF\\ 50L HFI K[P -F\\S6 A\\W YFI K[4 H[DF\\ SL8SM O;F. HFI K[P\nS/X56\"DF\\ 5FRG pt;[RSM WZFJT]\\ ›JFCL CMI K[ H[ 5MQFSTtJM DF8[ SL8SMG]\\ lJ38G SZ[ K[P\n",
        "घट पौधा ऐसी मिट्टी में उगता है जहाँ नाइट्रोजन की कमी होती है, इसलिए यह जरूरी नाइट्रोजन प्राप्त करने के लिए कीड़े खाता है। इसका चमकीला रंग कीड़ों को आकर्षित करता है, जो उस पर उतरते ही घट में गिर जाते हैं। ढक्कन बंद हो जाता है, जिससे कीड़ा अंदर फंस जाता है। घट में पाचक एंजाइमों के साथ एक तरल होता है जो कीड़े को पोषक तत्वों के लिए तोड़ देता है।"
    ),
    new TranslationSet(
        "Which of the following plants obtains nutrients by trapping and digesting insects?",
        "GLR[GFDF\\YL S. JG:5lT SL8SMG[ O;FJLG[ VG[ 5RFJLG[ 5MQFSTtJM D[/J[ K[m",
        "निम्नलिखित में से कौन सा पौधा कीड़ों को फंसाकर और पचाकर पोषक तत्व प्राप्त करता है?"
    ),
    new TranslationSet("Cuscuta", "VDZJ[,", "कस्कूटा"),
    new TranslationSet("Pitcher Plant", "S/X56\"", "घट पौधा"),
    new TranslationSet("Sunflower", ";}I\"D]BL", "सूरजमुखी"),
    new TranslationSet("Lotus", "SD/", "कमल"),
    new TranslationSet(
        "Click on the root nodules to view the Rhizobium bacteria inside",
        "D}/U\\l0SF 5Z ¬§S SZLG[ V\\NZ ZC[,F ZF.hMlAID A[S8[lZIF H]VMP",
        "अंदर के राइज़ोबियम बैक्टीरिया को देखने के लिए जड़ की गाँठों पर क्लिक करें"
    ),
    new TranslationSet(
        "Rhizobium bacteria help add nitrogen to the soil through biological fixation. In return, they receive food and shelter from the plant. This is called symbiosis.",
        "ZF.hMlAID A[S8[lZIF H{lJS :YF5G \u00a3FZF HDLGDF\\ GF>8=MHG pD[ZJFDF\\ DNN SZ[ K[P  AN,FDF\\4 T[DG[ JG:5lTDF\\YL BMZFS VG[ J;JF8 D/[ K[P VFG[ ;C“JG SC[JFI K[P",
        "अंदर के राइज़ोबियम बैक्टीरिया को देखने के लिए जड़ की गाँठों पर क्लिक करें"
    ),
    new TranslationSet(
        "The nitrogen compound is now used by plants to support their growth.",
        "GF>8=MHG ;\\IMHGMGM p5IMU CJ[ JG:5lT T[DGF ;FZF lJSF; DF8[ SZ[ K[P",
        "नाइट्रोजन यौगिक अब पौधों द्वारा उनकी वृद्धि को समर्थन देने के लिए उपयोग किया जाता है।"
    ),
    new TranslationSet(
        "Which of the following plants shows a symbiotic relationship to obtain nutrients?",
        "GLR[GFDF\\YL S. JG:5lT 5MQFSTtJM D[/JJF DF8[ ;C“JG NXF\"J[ K[m",
        "निम्नलिखित में से कौन सा पौधा पोषक तत्व प्राप्त करने के लिए सहजीवी संबंध दिखाता है?"
    ),
    new TranslationSet("Pea Plant and Rhizobium", "J8F6FGM KM0 VG[ ZF.hMlAID", "मटर का पौधा और राइज़ोबियम"),
    new TranslationSet("Cuscuta and Mango Tree", "VDZJ[, VG[ VF\\AFG]\\ J'1F", "कस्कूटा और आम का पेड़"),
    new TranslationSet("Pitcher Plant and Insects", "S/X56\" VG[ SL8SM", "घट पौधा और कीड़े"),
    new TranslationSet("Rose Plant and Soil", "U],FAGM KM0 VG[ HDLG", "गुलाब का पौधा और मिट्टी"),
    new TranslationSet(
        "Incorrect! There's no specific symbiotic relationship here; the rose plant just absorbs nutrients from the soil like most plants.",
        "BM8]\\¶ VCL\\ SM. RMSS; ;C“JG ;\\A\\W GYL; DM8FEFUGF JG:5lTGL H[D U],FAGL JG:5lT 56 HDLGDF\\YL 5MQFSTtJM XMQFL ,[ K[P",
        "गलत! यहाँ कोई विशेष सहजीवी संबंध नहीं है; गुलाब का पौधा अधिकांश पौधों की तरह मिट्टी से पोषक तत्व अवशोषित करता है।"
    ),
    new TranslationSet(
        "Incorrect! The pitcher plant is insectivorous, not symbiotic. It traps and digests insects for nutrients.",
        "BM8]\\¶ S/X56\" SL8SE1FL K[4 ;C“JL GYLP  T[ H\\T]VMG[ O;FJ[ K[ VG[ 5MQFSTtJM DF8[ T[DG]\\ 5FRG SZ[ K[P",
        "गलत! घट पौधा कीटभक्षी है, सहजीवी नहीं। यह पोषक तत्वों के लिए कीड़ों को फंसाता और पचाता है।"
    ),
    new TranslationSet(
        "Incorrect! This is a parasitic relationship, not symbiotic. Cuscuta harms the mango tree by taking its nutrients.",
        "BM8]\\¶ T[ V[S 5ZM5“JL ;\\A\\W K[4 ;C“JG ;\\A\\W GYLP ",
        "गलत! यह परजीवी संबंध है, सहजीवी नहीं। कस्कूटा आम के पेड़ को इसके पोषक तत्व लेकर नुकसान पहुँचाता है।"
    ),
    new TranslationSet(
        "Correct! The Pea Plant and Rhizobium bacteria share a symbiotic relationship where the bacteria fix nitrogen for the plant, and the plant provides food and shelter to the bacteria.",
        ";FR]\\¶ J8F6FG]\\ KM0 VG[ ZF.hMlAID A[S8[lZIF JrR[ ;C“JG ;\\A\\W K[4 HIF\\ A[S8[lZIF JG:5lT DF8[ GF>8=MHGG]\\ :YF5G SZ[ K[ VG[ JG:5lT A[S8[lZIFG[ BMZFS VG[ J;JF8 5}ZM 5F0[ K[P",
        "सही! मटर का पौधा और राइज़ोबियम बैक्टीरिया एक सहजीवी संबंध साझा करते हैं जहाँ बैक्टीरिया पौधे के लिए नाइट्रोजन स्थिर करते हैं, और पौधा बैक्टीरिया को भोजन और आश्रय प्रदान करता है।"
    ),
    new TranslationSet(
        "Why does the pitcher plant trap insects even though it can perform photosynthesis?",
        "S/X56\" ›SFX;\\`,[QF6 SZL XS[ K[4 KTF\\ T[ SL8SMG[ XF DF8[\u00a0O;FJ[\u00a0K[m",
        "घट पौधा प्रकाश संश्लेषण कर सकता है, फिर भी यह कीड़ों को क्यों फंसाता है?"
    ),
    new TranslationSet("To get nitrogen from insects", "SL8SMDF\\YL GF>8=MHG D[/JJF", "कीड़ों से नाइट्रोजन प्राप्त करने के लिए"),
    new TranslationSet("To absorb oxygen from insects", "SL8SMDF\\YL VMlS;HG XMQFL ,[JF", "कीड़ों से ऑक्सीजन अवशोषित करने के लिए"),
    new TranslationSet("To produce more chlorophyll", "JW] ClZTßjI AGFJJF", "अधिक क्लोरोफिल उत्पन्न करने के लिए"),
    new TranslationSet("To help with pollination", "5ZFUGIGDF\\ DNN SZJF", "परागण में मदद करने के लिए"),
    new TranslationSet("Incorrect! Pollination is about reproduction, not nutrition.", "BM8]\\¶ 5ZFUGIG 5MQF6 ;FY[ GCL\\4 5Z\\T] ›HGG ;FY[ ;\\A\\lWT K[P", "गलत! परागण प्रजनन के बारे में है, पोषण के बारे में नहीं।"),
    new TranslationSet("Incorrect! Insects have no role in chlorophyll production.", "T[ BM8]\\ K[¶ ClZTßjIGF pt5FNGDF\\ SL8SM SM. E}lDSF EHJTF GYLP", "गलत! कीड़ों की क्लोरोफिल उत्पादन में कोई भूमिका नहीं है।"),
    new TranslationSet("Incorrect! Plants get oxygen through respiration, not from insects.", "T[ BM8]\\ K[¶ JG:5lTG[ ù;G \u00a3FZF VMSl;HG D/[ K[4 SL8SM \u00a3FZF GCL\\P", "गलत! पौधे श्वसन के माध्यम से ऑक्सीजन प्राप्त करते हैं, कीड़ों से नहीं।"),
    new TranslationSet(
        "Correct! The pitcher plant traps insects to obtain nitrogen, which is often lacking in the nutrient-poor soil where it grows.",
        ";FR]\\ K[4  S/X56\" SL8SMG[ O;FJLG[ GF>8=MHG D[/J[ K[4 H[ HDLGDF\\ T[ pU[ K[ T[DF\\ 36LJFZ VF 5MQFSTtJMGL p65 CMI K[P",
        "सही! घट पौधा नाइट्रोजन प्राप्त करने के लिए कीड़ों को फंसाता है, जो अक्सर उस पोषक तत्वों की कमी वाली मिट्टी में कमी होती है जहाँ यह उगता है।"
    ),
    new TranslationSet(
        "In a parasitic relationship between Cuscuta and a host plant, which of the following is TRUE?",
        "VDZJ[, VG[ IHDFG JG:5lT JrR[GF 5ZM5“JL ;\\A\\WDF\\4 GLR[GFDF\\YL SI]\\ ;FR]\\ K[m",
        "कस्कूटा और मेजबान पौधे के बीच परजीवी संबंध में, निम्नलिखित में से कौन सा सत्य है?"
    ),
    new TranslationSet("Cuscuta benefits while host is harmed.", "VDZJ[,G[ OFINM YFI K[ HIFZ[ IHDFG JG:5lTG[ G]S;FG YFI K[P", "कस्कूटा को लाभ होता है जबकि मेजबान को नुकसान होता है।"),
    new TranslationSet("Both Cuscuta and host benefit equally.", "VDZJ[, VG[ IHDFG A\\G[G[ ;DFG ZLT[ OFINM YFI K[P", "कस्कूटा और मेजबान दोनों को समान लाभ होता है।"),
    new TranslationSet("Host provides food to Cuscuta as a favour.", "IHDFG JG:5lT VDZJ[,G[ BMZFS 5}ZM 5F0[ K[P", "मेजबान कस्कूटा को उपकार के रूप में भोजन प्रदान करता है।"),
    new TranslationSet("Cuscuta performs photosynthesis and shares food with host.", "VDZJ[, ›SFX;\\`,[QF6 SZ[ K[ VG[ IHDFG ;FY[ BMZFS JC[\\R[ K[P", "कस्कूटा प्रकाश संश्लेषण करता है और मेजबान के साथ भोजन साझा करता है।"),
    new TranslationSet("Incorrect! Cuscuta cannot perform photosynthesis; it depends entirely on the host.", "BM8]\\¶ S:S}8F ›SFX;\\`,[QF6 SZL XST]\\ GYL; T[ ;\\5}\"656[ IHDFG 5Z lG\"EZ K[P", "गलत! कस्कूटा प्रकाश संश्लेषण नहीं कर सकता; यह पूरी तरह मेजबान पर निर्भर है।"),
    new TranslationSet("Incorrect! Plants don’t “favour” others; parasitism is one-sided.", "BM8]\\¶ 5¡WFVM VgIG[ cp5SFZc SZTF GYL; 5ZM5“JG V[STZOL K[P", "गलत! पौधे दूसरों को 'उपकार' नहीं करते; परजीविता एकतरफा होती है।"),
    new TranslationSet("Incorrect! That describes symbiosis, not parasitism.", "BM8]\\¶ T[ ;C“JGG]\\ J\"6G SZ[ K[4 5ZM5“JGG]\\ GCL\\P", "गलत! यह सहजीवन का वर्णन करता है, परजीविता का नहीं।"),
    new TranslationSet(
        "Correct! In parasitism, Cuscuta benefits by taking nutrients from the host, which is harmed as it loses its own nutrients.",
        ";FR]\\¶ 5ZM5“JL4 VDZJ[,G[ IHDFG 5F;[YL 5MQFSTtJM ,.G[ OFINM YFI K[ HIFZ[ IHDFGG[  T[GF 5MQFSTtJM U]DFJJFYL G]SXFG YFI K[P",
        "सही! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
    ),
    new TranslationSet(
        "Incorrect",
        "BM8]\\",
        "गलत! यह गति सही होती अगर कार 6 सेकंड में 127.8 मीटर तय करती, लेकिन उसने 140 मीटर तय की।"
    ),
    new TranslationSet(
        "Correct",
        ";FR]\\",
        "गलत! यह गति सही होती अगर कार 6 सेकंड में 127.8 मीटर तय करती, लेकिन उसने 140 मीटर तय की।"
    ) ,
    new TranslationSet(
        "Accuracy",
        "RMS;F.",
        "गलत! यह गति सही होती अगर कार 6 सेकंड में 127.8 मीटर तय करती, लेकिन उसने 140 मीटर तय की।"
    )  ,
    new TranslationSet(
        "Summary",
        ";FZF\\X",
        "गलत! यह गति सही होती अगर कार 6 सेकंड में 127.8 मीटर तय करती, लेकिन उसने 140 मीटर तय की।"
    ),
};
        translationSets.Add(new TranslationSet(
            "Incorrect!  The Pea Plant and Rhizobium bacteria share a symbiotic relationship where the bacteria fix nitrogen for the plant, and the plant provides food and shelter to the bacteria.",
            "BM8]\\¶ J8F6FG]\\ KM0 VG[ ZF.hMlAID A[S8[lZIF JrR[ ;C“JG ;\\A\\W K[4 HIF\\ A[S8[lZIF JG:5lT DF8[ GF>8=MHGG]\\ :YF5G SZ[ K[ VG[ JG:5lT A[S8[lZIFG[ BMZFS VG[ J;JF8 5}ZM 5F0[ K[P",
            "गलत! मटर का पौधा और राइज़ोबियम बैक्टीरिया एक सहजीवी संबंध साझा करते हैं जहाँ बैक्टीरिया पौधे के लिए नाइट्रोजन स्थिर करते हैं, और पौधा बैक्टीरिया को भोजन और आश्रय प्रदान करता है।"
        ));

        translationSets.Add(new TranslationSet(
            "Incorrect!  The pitcher plant traps insects to obtain nitrogen, which is often lacking in the nutrient-poor soil where it grows.",
            "T[ BM8]\\ K[¶ S/X56\" SL8SMG[ O;FJLG[ GF>8=MHG D[/J[ K[4 H[ HDLGDF\\ T[ pU[ K[ T[DF\\ 36LJFZ VF 5MQFSTtJMGL p65 CMI K[P",
            "गलत! घट पौधा नाइट्रोजन प्राप्त करने के लिए कीड़ों को फंसाता है, जो अक्सर उस पोषक तत्वों की कमी वाली मिट्टी में कमी होती है जहाँ यह उगता है।"
        ));

        translationSets.Add(new TranslationSet(
            "Incorrect!  In parasitism, Cuscuta benefits by taking nutrients from the host, which is harmed as it loses its own nutrients.",
            "BM8]\\¶ 5ZM5“JL4 VDZJ[,G[ IHDFG 5F;[YL 5MQFSTtJM ,.G[ OFINM YFI K[ HIFZ[ IHDFGG[  T[GF 5MQFSTtJM U]DFJJFYL G]SXFG YFI K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));
        translationSets.Add(new TranslationSet(
            "Parasitic plants do not have chlorophyll and rely on host plants to get th",

            "BM8]\\¶ 5ZM5“JLDF\\4 VDZJ[,G[ IHDFG 5F;[YL 5MQFSTtJM ,.G[ OFINM YFI K[ HIFZ[ IHDFGG[  T[GF 5MQFSTtJM U]DFJJFYL G]SXFG YFI K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));

        translationSets.Add(new TranslationSet(
            "In a symbiotic relationship, how are both plants benefitted? ",
            ";C“JGDF\\4 A\\G[ JG:5lTG[ S[JL ZLT[ OFINM YFI K[m",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));
        translationSets.Add(new TranslationSet(
            "One plant grows while the other withers.",
            "V[S JG:5lT J'l\u00a3 5FD[ K[ HIFZ[ AL“ ;]SF. HFI K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));
        translationSets.Add(new TranslationSet(
            "One plant provides nutrients, other helps in water absorption.",
            "V[S JG:5lT 5MQFSTtJM 5}ZF 5F0[ K[4 VG[ AL“ 5F6LGF XMQF6DF\\ DNN SZ[ K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));
        translationSets.Add(new TranslationSet(
            "Both plants compete for sunlight.",
            "A\\G[ JG:5lT ;}I\"›SFX D[/JJF DF8[ :5WF\" SZ[ K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "One plant protects itself by harming the other.",
            "V[S JG:5lT AL“G[ G]S;FG 5CM\\RF0LG[ 5MTFG]\\ Z1F6 SZ[ K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));
        translationSets.Add(new TranslationSet(
            "The pitcher plant grows in soil that lacks nitrogen, so it eats insects to get the nitrogen it needs. Its bright colour attracts insects, which fall into the pitcher when they land on it. The lid shuts, trapping the insect inside. The pitcher contains a liquid with digestive enzymes that break down the insect for nutrients.",
            "S/X56\" JG:5lT V[JL HDLGDF\\ pU[ K[ H[DF\\ GF>8=MHG VMKM CMI K[4 T[YL T[ H~ZL GF>8=MHG D[/JJF DF8[ SL8SMGM VFCFZ TZLS[ p5IMU SZ[ K[P\nT[GM T[H:JL Z\\U SL8SMG[ VFS\"QF[ K[4 H[ S/X56\"DF\\ ›J[XTFGL ;FY[ H T[DF\\ 50L HFI K[P -F\\S6 A\\W YFI K[4 H[DF\\ SL8SM O;F. HFI K[P\nS/X56\"DF\\ 5FRG pt;[RSM WZFJT]\\ ›JFCL CMI K[ H[ 5MQFSTtJM DF8[ SL8SMG]\\ lJ38G SZ[ K[P\n",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            " and rely on host plants to get their food.\nCuscuta, also known as Amarbel, is a type of parasitic plant that wraps around the stem and leaves of a host plant to take nutrients from it.",
            "S/X56\" JG:5lT V[JL HDLGDF\\ pU[ K[ H[DF\\ GF>8=MHG VMKM CMI K[4 T[YL T[ H~ZL GF>8=MHG D[/JJF DF8[ SL8SMGM VFCFZ TZLS[ p5IMU SZ[ K[P\nT[GM T[H:JL Z\\U SL8SMG[ VFS\"QF[ K[4 H[ S/X56\"DF\\ ›J[XTFGL ;FY[ H T[DF\\ 50L HFI K[P -F\\S6 A\\W YFI K[4 H[DF\\ SL8SM O;F. HFI K[P\nS/X56\"DF\\ 5FRG pt;[RSM WZFJT]\\ ›JFCL CMI K[ H[ 5MQFSTtJM DF8[ SL8SMG]\\ lJ38G SZ[ K[P\n",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "Click on the Rhizobium bacteria to see how it converts nitrogen into compounds like ammonia.",
            "ZF.hMlAID A[S8[lZIF GF.8=MHGG[ V[DMlGIF H[JF ;\\IMHGMDF\\ S[JL ZLT[ ~5F\\TlZT SZ[ K[ T[ ‘[JF DF8[ T[GF 5Z ¬§S SZMP",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "Activity is Complete",
            "›J'lT 5}6\" Y.P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "Correct!",
            ";FR]\\¶",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "Incorrect!",
            "BM8]\\¶",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
      ));translationSets.Add(new TranslationSet(
            "Click on Saprophytes to learn in detail. Zoom in Saprophytes. ",
            "D'TM5“JL lJX[ lJUTJFZ ‘6JF DF8[ ¬§S SZMP D'TM5“JL 5Z h}D SZMP",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "Saprotrophs feed on dead and decaying matter. What role do they play in nature?",
            "D'TM5“JL DZ[,F\\ VG[ 1FI 5FD[,F\\ 5NFYM\" 5Z “J\\T ZC[K[P T[VM ›S'lTDF\\ X]\\ E}lDSF EHJ[ K[m",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "They produce their own food using sunlight.",
            "T[VM ;}I\"›SFXGM p5IMU SZLG[5MTFGM BMZFS ‘T[AGFJ[K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "They decompose organic matter, returning nutrients to the soil.",
            "T[VM H{J 5NFYM\"G[ ;0FJLG[ 5MQFSTtJM HDLGDF\\ 5FKF D}S[K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "They live inside other plants and take their food.",
            "T[VM VgI JG:5lTVMDF\\ ZC[ K[ VG[ T[DGM BMZFS ,. ,[ K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));translationSets.Add(new TranslationSet(
            "They trap insects to get nutrients.",
            "T[VM 5MQFSTtJM D[/JJF DF8[ SL8SMG[ O;FJ[ K[P",
            "गलत! परजीविता में, कस्कूटा मेजबान से पोषक तत्व लेकर लाभ उठाता है, जिसे अपने पोषक तत्व खोने से नुकसान होता है।"
        ));

        // Example usage
        Debug.Log(GetTranslation("Euglena", "Hindi")); // Outputs: यूग्लीना
        Debug.Log(GetTranslation("यूग्लीना", "Gujarati")); // Outputs: I]u,[GF
        Debug.Log(GetTranslation("A[S8[lZIF", "English")); // Outputs: Activity

        List<TMP_Text> AllTexts = GetAllTMPTextsInScene();
        foreach (var t in AllTexts)
        {
            if (t.gameObject.name != "LanguageName" && t.gameObject.name != "TotalTimeText" && t.gameObject.name != "CurrentTimeText")
            {
                t.gameObject.AddComponent<GetTranslation>();
            }
        }
    }

    public List<TMP_Text> GetAllTMPTextsInScene()
    {
        List<TMP_Text> tmpTexts = new List<TMP_Text>();

        // Find all GameObjects in the scene
        GameObject[] allObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();

        // Iterate through each root GameObject
        foreach (GameObject obj in allObjects)
        {
            // Get all TMP_Text components in this object and its children
            TMP_Text[] textsInObject = obj.GetComponentsInChildren<TMP_Text>(true); // true includes inactive objects
            tmpTexts.AddRange(textsInObject);
        }

        // Optional: Log the found TMP_Text components and their text
        if (tmpTexts.Count > 0)
        {
            Debug.Log($"Found {tmpTexts.Count} TMP_Text components in the scene:");
            foreach (TMP_Text tmpText in tmpTexts)
            {
                Debug.Log($"Object: {tmpText.gameObject.name}, Text: {tmpText.text}");
            }
        }
        else
        {
            Debug.Log("No TMP_Text components found in the scene.");
        }

        return tmpTexts;
    }

    // Method to get translation from any input language to target language
    public string GetTranslation(string input, string targetLanguage)
    {
        // Find the translation set that contains the input string
        TranslationSet matchingSet = translationSets.FirstOrDefault(set => set.Contains(input));

        if (matchingSet != null)
        {
            string result = matchingSet.GetTranslation(targetLanguage);
            if (result != null)
            {
                return result;
            }
            else
            {
                Debug.LogWarning($"Target language '{targetLanguage}' not supported.");
                return input; // Return input if target language is invalid
            }
        }

        Debug.LogWarning($"No translation found for input: '{input}'");
        return input; // Return input if no match found
    }
}