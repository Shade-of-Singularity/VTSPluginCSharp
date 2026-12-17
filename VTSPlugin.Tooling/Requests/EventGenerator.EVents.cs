namespace VTSPlugin.Tooling.Requests;

static partial class EventGenerator
{
    public static readonly List<EventInfo> Events = [
        new() {
            Name = "TestEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#test-event",
            JsonAPI = """
            {
                "yourTestMessage": "text the event will return",
                "counter": 672
            }
            """,
        },
        new() {
            Name = "ModelLoadedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-loadedunloaded",
            JsonAPI = """
            {
                "modelLoaded": true,
                "modelName": "My VTS Model Name",
                "modelID": "165131471d8a4e42aae01a9738f255ef"
            }
            """,
        },
        new() {
            Name = "TrackingStatusChangedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#lostfound-tracking",
            JsonAPI = """
            {
                "faceFound": true,
                "leftHandFound": false,
                "rightHandFound": false
            }
            """,
        },
        new() {
            Name = "BackgroundChangedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#background-changed",
            JsonAPI = """
            {
                "backgroundName": "my_cool_background"
            }
            """,
        },
        new() {
            Name = "ModelConfigChangedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-config-modified",
            JsonAPI = """
            {
                "modelID": "UniqueIDToIdentifyThisModelBy",
                "modelName": "My Cool Model",
                "hotkeyConfigChanged": true
            }
            """,
        },
        new() {
            Name = "ModelMovedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-movedresizedrotated",
            JsonAPI = """
            {
                "modelID": "UniqueIDToIdentifyThisModelBy",
                "modelName": "My Cool Model",
                "modelPosition": {
                    "positionX": -0.20491,
                    "positionY": 0.1,
                    "size": -74.49664306640625,
                    "rotation": 341.3
                }
            }
            """,
        },
        new() {
            Name = "ModelOutlineEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-outline-changed",
            JsonAPI = """
            {
                "modelName": "My VTS Model Name",
                "modelID": "165131471d8a4e42aae01a9738f255ef",
                "convexHull": [
                    {
                        "x": 0.200516939163208,
                        "y": 0.8014626502990723,
                    },
                    {
                        "x": 0.5141212940216064,
                        "y": -0.297398179769516,
                    },
                    {
                        "x": 0.28484871983528137,
                        "y": -1.1670516729354858,
                    },
                    {
                        "x": 0.1435088962316513,
                        "y": -0.30985555052757263,
                    },
                    {
                        "x": 0.5271111130714417,
                        "y": 0.7104558944702148,
                    },
                    {
                        "x": 0.28484871983528137,
                        "y": -1.1670516729354858,
                    },
                    {
                        "x": 0.5141212940216064,
                        "y": -0.297398179769516
                    }
                ],
                "convexHullCenter": {
                    "x": 0.3527252674102783,
                    "y": -0.24669097363948822,
                },
                "windowSize": {
                    "x": 1920,
                    "y": 1080
                }
            }
            """,
        },
        new() {
            Name = "HotkeyTriggeredEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#hotkey-triggered",
            JsonAPI = """
            {
                "hotkeyID": "21bf7ade9e664f3ec29d05156e4ce5c1",
                "hotkeyName": "Eyes Cry",
                "hotkeyAction": "ToggleExpression",
                "hotkeyFile": "EyesCry.exp3.json",
                "hotkeyTriggeredByAPI": false,
                "modelID": "d8ee771d2909873b1aa0226d03ef4f51",
                "modelName": "Akari",
                "isLive2DItem": false
            }
            """,
        },
        new() {
            Name = "ExpressionToggledEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#expression-activateddeactivated-event",
            JsonAPI = """
            {
                "modelID": "d8ee771d2909873b1aa0226d03ef4f51",
                "modelName": "Akari",
                "isLive2DItem": false,
                "itemInstanceID": "",
                "justLoaded": false,
                "expressionFile": "EyesCry.exp3.json",
                "expressionName": "EyesCry",
                "active": true
            }
            """,
        },
        new() {
            Name = "ModelAnimationEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#animation-event-triggered",
            JsonAPI = """
            {
                "animationEventType": "Custom",
                "animationEventTime": 0.423317,
                "animationEventData": "My Test Event 123456789",
                "animationName": "event_test_anim_4_final.motion3.json",
                "animationLength": 1.6670000553131104,
                "isIdleAnimation": false,
                "modelID": "4a7b131d2394f7ae61b0226d00ef471e",
                "modelName": "Akari",
                "isLive2DItem": false
            }
            """,
        },
        new() {
            Name = "ItemEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#item-event",
            JsonAPI = """
            {
                "itemEventType": "ItemClicked",
                "itemInstanceID": "3dcfc2456ac94a37bad369ec1875a15b",
                "itemFileName": "my_item.png",
                "itemPosition": {
                    "x": -0.34229445457458496,
                    "y": 0.515410304069519
                }
            }
            """,
        },
        new() {
            Name = "ModelClickedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-clicked-event",
            JsonAPI = """
            {
                "modelLoaded": true,
                "loadedModelID": "d87b771d2902473bbaa0226d03ef4754",
                "loadedModelName": "Akari",
                "modelWasClicked": true,
                "mouseButtonID": 0,
                "clickPosition": {
                    "x": -0.15343914926052094,
                    "y": 0.34593725204467773,
                },
                "windowSize": {
                    "x": 2268,
                    "y": 1243,
                },
                "clickedArtMeshCount": 2,
                "artMeshHits": [
                    {
                        "artMeshOrder": 0,
                        "isMasked": false,
                        "hitInfo": {
                            "modelID": "d87b771d2902473bbaa0226d03ef4754",
                            "artMeshID": "hair_right6",
                            "angle": 130.80455017089844,
                            "size": 1.0,
                            "vertexID1": 80,
                            "vertexID2": 76,
                            "vertexID3": 75,
                            "vertexWeight1": 0.4725686013698578,
                            "vertexWeight2": 0.07506437599658966,
                            "vertexWeight3": 0.45236700773239136
                        }
                    },
                    {
                        "artMeshOrder": 1,
                        "isMasked": true,
                        "hitInfo": {
                            "modelID": "d87b771d2902473bbaa0226d03ef4754",
                            "artMeshID": "face_skin",
                            "angle": 63.90638732910156,
                            "size": 1.0,
                            "vertexID1": 75,
                            "vertexID2": 71,
                            "vertexID3": 70,
                            "vertexWeight1": 0.3965734839439392,
                            "vertexWeight2": 0.06637920439243317,
                            "vertexWeight3": 0.5370473265647888
                        }
                    }
                ]
            }
            """,
        },
        new() {
            Name = "PostProcessingEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#post-processing-event",
            JsonAPI = """
            {
                "currentOnState": true,
                "currentPreset": "my_preset"
            }
            """,
        },
        new() {
            Name = "Live2DCubismEditorConnectedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#live2d-cubism-editor-connected-event",
            JsonAPI = """
            {
                "tryingToConnect": true,
                "connected": true,
                "shouldSendParameters": false
            }
            """,
        },
        new() {
            Name = "ArtMeshTrackingEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#track-custom-point-on-artmesh-event",
            JsonAPI = """
            {
                "modelLoaded": true,
                "modelID": "d87b771d2902473bbaa0226d03ef4754",
                "windowSize": {
                    "x": 1920,
                    "y": 1080,
                },
                "subscribedPointsCount": 2,
                "foundPointsCount": 2,
                "eventCounter": 147,
                "trackingPoints": [
                    {
                        "trackingPointID": "Tracked Point on Hair",
                        "artMeshVisible": true,
                        "position": {
                            "x": 0.142,
                            "y": 0.381,
                        },
                        "rotation": 217.4,
                        "size": 0.073,
                    },
                    {
                        "trackingPointID": "Some other tracked point 1234",
                        "artMeshVisible": false,
                        "position": {
                            "x": 0.019,
                            "y": 0.445,
                        },
                        "rotation": 94.1,
                        "size": 0.051
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ArtMeshOutlineEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#track-artmesh-outline-event",
            JsonAPI = """
            {
                "modelLoaded": true,
                "modelID": "d87b771d2902473bbaa0226d03ef4754",
                "windowSize": {
                    "x": 1920,
                    "y": 1080,
                },
                "subscribedArtMeshCount": 2,
                "foundArtMeshCount": 2,
                "eventCounter": 147,
                "artMeshOutlines": [
                    {
                        "artMeshID": "hair_right6",
                        "artMeshVisible": true,
                        "outlineCount": 1,
                        "outlineArea": 0.0842,
                        "outlinePoints": [
                            {
                                "points": [
                                    0.1421,
                                    0.3812,
                                    0.1388,
                                    0.3901,
                                    0.134,
                                    0.3964,
                                    0.1271,
                                    0.4003,
                                    0.1198,
                                    0.4014,
                                    0.1124,
                                    0.3994,
                                    0.1062,
                                    0.3947,
                                    0.1019,
                                    0.3878,
                                    0.1001,
                                    0.38,
                                    0.1011,
                                    0.3722,
                                    0.1048,
                                    0.3654,
                                    0.1109,
                                    0.3604,
                                    0.1182,
                                    0.3578,
                                    0.1259,
                                    0.3578,
                                    0.1331,
                                    0.3602,
                                    0.1391,
                                    0.3649,
                                    0.1429,
                                    0.3717,
                                    0.1443,
                                    0.3794,
                                    0.1421,
                                    0.3812
                                ]
                            }
                        ]
                    },
                    {
                        "artMeshID": "face_skin",
                        "artMeshVisible": true,
                        "outlineCount": 1,
                        "outlineArea": 0.2341,
                        "outlinePoints": [
                            {
                                "points": [
                                    0.0191,
                                    0.4451,
                                    0.0088,
                                    0.4502,
                                    -0.0021,
                                    0.4511,
                                    -0.0127,
                                    0.4476,
                                    -0.0214,
                                    0.4403,
                                    -0.0264,
                                    0.4303,
                                    -0.0271,
                                    0.4193,
                                    -0.0236,
                                    0.4089,
                                    -0.0163,
                                    0.4008,
                                    -0.0064,
                                    0.3961,
                                    0.0044,
                                    0.3953,
                                    0.0148,
                                    0.3985,
                                    0.0233,
                                    0.4054,
                                    0.0284,
                                    0.4151,
                                    0.0294,
                                    0.4259,
                                    0.0262,
                                    0.4362,
                                    0.0191,
                                    0.4451
                                ]
                            }
                        ]
                    }
                ]
            }
            """,
        },
    ];
}
