namespace VTSPlugin.Tooling.Requests;

partial class RequestGenerator
{
    public static readonly List<RequestInfo> Requests = [
        new() {
            Name = "APIStateRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#available-examples",
            JsonAPI = ""
        },
        new() {
            Name = "AuthenticationTokenRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#authentication",
            JsonAPI = """
            {
                "pluginName": "My Cool Plugin",
                "pluginDeveloper": "My Name",
                "pluginIcon": "iVBORw0.........KGgoA="
            }
            """,
        },
        new() {
            Name = "AuthenticationRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#authentication",
            JsonAPI = """
            {
                "pluginName": "My Cool Plugin",
                "pluginDeveloper": "My Name",
                "authenticationToken": "adcd-123-ef09-some-token-string-abcd"
            }
            """,
        },
        new() {
            Name = "StatisticsRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-current-vts-statistics",
            JsonAPI = ""
        },
        new() {
            Name = "VTSFolderInfoRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-list-of-vts-folders",
            JsonAPI = ""
        },
        new() {
            Name = "CurrentModelRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-the-currently-loaded-model",
            JsonAPI = ""
        },
        new() {
            Name = "AvailableModelsRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-a-list-of-available-vts-models",
            JsonAPI = ""
        },
        new() {
            Name = "ModelLoadRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#loading-a-vts-model-by-its-id",
            JsonAPI = """
            {
                "modelID": "UniqueIDOfModelToLoad"
            }
            """,
        },
        new() {
            Name = "MoveModelRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#moving-the-currently-loaded-vts-model",
            JsonAPI = """
            {
                "timeInSeconds": 0.2,
                "valuesAreRelativeToModel": false,
                "positionX": 0.1,
                "positionY": -0.7,
                "rotation": 16.3,
                "size": -22.5
            }
            """,
        },
        new() {
            Name = "HotkeysInCurrentModelRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-hotkeys-available-in-current-or-other-vts-model",
            JsonAPI = """
            {
                "modelID": "Optional_UniqueIDOfModel",
                "live2DItemFileName": "Optional_Live2DItemFileName"
            }
            """,
        },
        new() {
            Name = "HotkeyTriggerRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-execution-of-hotkeys",
            JsonAPI = """
            {
                "hotkeyID": "HotkeyNameOrUniqueIdOfHotkeyToExecute",
                "itemInstanceID": "Optional_ItemInstanceIdOfLive2DItemToTriggerThisHotkeyFor"
            }
            """,
        },
        new() {
            Name = "ExpressionStateRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-current-expression-state-list",
            JsonAPI = """
            {
                "details": true,
                "expressionFile": "myExpression_optional_1.exp3.json",
            }
            """,
        },
        new() {
            Name = "ExpressionActivationRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-activation-or-deactivation-of-expressions",
            JsonAPI = """
            {
                "expressionFile": "myExpression_1.exp3.json",
                "fadeTime": 0.5,
                "active": true
            }
            """,
        },
        new() {
            Name = "ArtMeshListRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-artmeshes-in-current-model",
            JsonAPI = ""
        },
        new() {
            Name = "ArtMeshAtPositionRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-artmeshes-at-position",
            JsonAPI = """
            {
                "x": 0.3,
                "y": -0.67,
                "visualize": 2.5
            }
            """,
        },
        new() {
            Name = "ColorTintRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#tint-artmeshes-with-color",
            JsonAPI = """
            {
                "colorTint": {
                    "colorR": 255,
                    "colorG": 150,
                    "colorB": 0,
                    "colorA": 255,
                    "mixWithSceneLightingColor": 1,
                },
                "artMeshMatcher": {
                    "tintAll": false,
                    "artMeshNumber": [1, 3, 5],
                    "nameExact": ["eye_white_left", "eye_white_right"],
                    "nameContains": ["mouth"],
                    "tagExact": ["MyExactTag"],
                    "tagContains": ["MyTag"],
                    "artMeshGroupIDExact": ["5c1dc47c3b7447efa3cdd1bca56f4c27"]
                }
            }
            """,
        },
        new() {
            Name = "SceneColorOverlayInfoRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-scene-lighting-overlay-color",
            JsonAPI = ""
        },
        new() {
            Name = "FaceFoundRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#checking-if-face-is-currently-found-by-tracker",
            JsonAPI = ""
        },
        new() {
            Name = "InputParameterListRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-available-tracking-parameters",
            JsonAPI = ""
        },
        new() {
            Name = "ParameterValueRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#get-the-value-for-one-specific-parameter,-default-or-custom",
            JsonAPI = """
            {
                "name": "MyCustomParamName1"
            }
            """,
        },
        new() {
            Name = "Live2DParameterListRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#get-the-value-for-all-live2d-parameters-in-the-current-model",
            JsonAPI = ""
        },
        new() {
            Name = "ParameterCreationRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#adding-new-tracking-parameters-custom-parameters",
            JsonAPI = """
            {
                "parameterName": "MyNewParamName",
                "explanation": "This is my new parameter.",
                "min": -50,
                "max": 50,
                "defaultValue": 10
            }
            """,
        },
        new() {
            Name = "ParameterDeletionRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#delete-custom-parameters",
            JsonAPI = """
            {
                "parameterName": "MyNewParamName"
            }
            """,
        },
        new() {
            Name = "InjectParameterDataRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#feeding-in-data-for-default-or-custom-parameters",
            JsonAPI = """
            {
                "faceFound": false,
                "mode": "set",
                "parameterValues": [
                    {
                        "id": "FaceAngleX",
                        "value": 12.31,
                    },
                    {
                        "id": "MyNewParamName",
                        "weight": 0.8,
                        "value": 0.7
                    }
                ]
            }
            """,
        },
        new() {
            Name = "GetCurrentModelPhysicsRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-physics-settings-of-currently-loaded-vts-model",
            JsonAPI = ""
        },
        new() {
            Name = "SetCurrentModelPhysicsRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#overriding-physics-settings-of-currently-loaded-vts-model",
            JsonAPI = """
            {
                "strengthOverrides": [
                    {
                        "id": "PhysicsSetting1",
                        "value": 1.5,
                        "setBaseValue": false,
                        "overrideSeconds": 2
                    }
                ],
                "windOverrides": [
                    {
                        "id": "",
                        "value": 85,
                        "setBaseValue": true,
                        "overrideSeconds": 5
                    }
                ]
            }
            """,
        },
        new() {
            Name = "NDIConfigRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#get-and-set-ndi-settings",
            JsonAPI = """
            {
                "setNewConfig": true,
                "ndiActive": true,
                "useNDI5": true,
                "useCustomResolution": true,
                "customWidthNDI": 1024,
                "customHeightNDI": 512
            }
            """,
        },
        new() {
            Name = "ItemListRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-available-items-or-items-in-scene",
            JsonAPI = """
            {
                "includeAvailableSpots": true,
                "includeItemInstancesInScene": true,
                "includeAvailableItemFiles": false,
                "onlyItemsWithFileName": "OPTIONAL_my_item_filename.png",
                "onlyItemsWithInstanceID": "OPTIONAL_InstanceIdOfItemInScene"
            }
            """,
        },
        new() {
            Name = "ItemLoadRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#loading-item-into-the-scene",
            JsonAPI = """
            {
                "fileName": "some_item_name.jpg",
                "positionX": 0,
                "positionY": 0.5,
                "size": 0.33,
                "rotation": 90,
                "fadeTime": 0.5,
                "order": 4,
                "failIfOrderTaken": false,
                "smoothing": 0,
                "censored": false,
                "flipped": false,
                "locked": false,
                "unloadWhenPluginDisconnects": true,
                "customDataBase64": "",
                "customDataAskUserFirst": true,
                "customDataSkipAskingUserIfWhitelisted": true,
                "customDataAskTimer": -1,
            }
            """,
        },
        new() {
            Name = "ItemUnloadRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#removing-item-from-the-scene",
            JsonAPI = """
            {
                "unloadAllInScene": false,
                "unloadAllLoadedByThisPlugin": false,
                "allowUnloadingItemsLoadedByUserOrOtherPlugins": true,
                "instanceIDs":
                [
                    "SomeInstanceIdOfItemToUnload", "SomeOtherInstanceIdOfItemToUnload",
                ],
                "fileNames":
                [
                    "UnloadAllItemInstancesWithThisFileName", "SomeOtherFileName"
                ]
                }
            """,
        },
        new() {
            Name = "ItemAnimationControlRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#controling-items-and-item-animations",
            JsonAPI = """
            {
                "itemInstanceID": "ItemInstanceId",
                "framerate": 12,
                "frame": 3,
                "brightness": 1,
                "opacity": 1,
                "setAutoStopFrames": true,
                "autoStopFrames": [0, 7, 26],
                "setAnimationPlayState": true,
                "animationPlayState": true
            }
            """,
        },
        new() {
            Name = "ItemMoveRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#moving-items-in-the-scene",
            JsonAPI = """
            {
                "itemsToMove":
                [
                    {
                        "itemInstanceID": "ItemInstanceId",
                        "timeInSeconds": 1,
                        "fadeMode": "easeOut",
                        "positionX": 0.2,
                        "positionY": -0.8,
                        "size": 0.6,
                        "rotation": 180,
                        "order": -1000,
                        "setFlip": true,
                        "flip": false,
                        "userCanStop": true,
                    },
                    {
                        "itemInstanceID": "SomeOther_ItemInstanceId",
                        "timeInSeconds": 0.5,
                        "fadeMode": "zip",
                        "positionX": 1,
                        "positionY": 1,
                        "size": 0.3,
                        "rotation": 0,
                        "order": 25,
                        "setFlip": false,
                        "flip": false,
                        "userCanStop": false
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ItemSortRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#set-item-within-model-sorting-order",
            JsonAPI = """
            {
                "itemInstanceID": "b616cf51fe3444729ccbf6ee54a14d1a",
                "frontOn": true,
                "backOn": true,
                "setSplitPoint": "UseArtMeshID",
                "setFrontOrder": "UseArtMeshID",
                "setBackOrder": "UseSpecialID",
                "splitAt": "MyArtMeshIDInItemModel91",
                "withinModelOrderFront": "MyArtMeshIDInMainModel73",
                "withinModelOrderBack": "FullyInBack"
            }
            """,
        },
        new() {
            Name = "ArtMeshSelectionRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#asking-user-to-select-artmeshes",
            JsonAPI = """
            {
                "textOverride": "This text is shown over the ArtMesh selection list.",
                "helpOverride": "This text is shown when the user presses the ? button.",
                "requestedArtMeshCount": 5,
                "activeArtMeshes": [
                    "D_BODY_00",
                    "D_ARM_R_05"
                ]
            }
            """,
        },
        new() {
            Name = "ItemPinRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#pin-items-to-the-model",
            JsonAPI = """
            {
                "pin": true,
                "itemInstanceID": "4a241269394f463ca16b8b21aa636568",
                "angleRelativeTo": "RelativeToModel",
                "sizeRelativeTo": "RelativeToWorld",
                "vertexPinType": "Provided",
                "pinInfo": {
                    "modelID": "d87b771d2902473bbaa0226d03ef4754",
                    "artMeshID": "hair_right_4",
                    "angle": 23.938,
                    "size": 0.33,
                    "vertexID1": 17,
                    "vertexID2": 9,
                    "vertexID3": 55,
                    "vertexWeight1": 0.25928378105163576,
                    "vertexWeight2": 0.6850675940513611,
                    "vertexWeight3": 0.055648624897003177
                }
            }
            """,
        },
        new() {
            Name = "PostProcessingListRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#get-list-of-post-processing-effects-and-state",
            JsonAPI = """
            {
                "fillPostProcessingPresetsArray": true,
                "fillPostProcessingEffectsArray": true,
                "effectIDFilter":
                [
                    "ASCII",
                    "ColorGrading",
                    "WeatherEffects",
                    "ChromaticAberration"
                ]
            }
            """,
        },
        new() {
            Name = "PostProcessingUpdateRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#set-post-processing-effects",
            JsonAPI = """
            {
                "postProcessingOn": true,
                "setPostProcessingPreset": false,
                "setPostProcessingValues": true,
                "presetToSet": "",
                "postProcessingFadeTime": 1.3,
                "setAllOtherValuesToDefault": true,
                "usingRestrictedEffects": false,
                "randomizeAll": false,
                "randomizeAllChaosLevel" : 0.0,
                "postProcessingValues": [
                    {
                        "configID": "Backlight_Strength",
                        "configValue": "0.8",
                    },
                    {
                        "configID": "Bloom_Strength",
                        "configValue": "1.0",
                    },
                    {
                        "configID": "Bloom_StreakVertical",
                        "configValue": "false",
                    },
                    {
                        "configID": "Bloom_StreakColorTint",
                        "configValue": "220308FF"
                    }
                ]
            }
            """,
        },
        new() {
            Name = "EventSubscriptionRequest",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#subscribing-and-unsubscribing",
            JsonAPI = """
            {
                "eventName": "ModelLoadedEvent",
                "subscribe": true,
                "config": {}
            }
            """,
        },
    ];
}
